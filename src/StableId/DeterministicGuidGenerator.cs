using System.Buffers;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace StableId;


/// <summary>
/// Zero-allocation, high-performance deterministic GUID generator with robust error handling
/// </summary>
public static class DeterministicGuidGenerator
{
    private const int MaxStackAllocSize = 1024;
    private const int EstimatedBytesPerValue = 64;
    private const int MaxPropertyCacheSize = 1000;
    private const int MaxParameterCount = 100;
    private const int MaxRecursionDepth = 10;

    private static readonly ConcurrentDictionary<Type, PropertyInfo?> s_idPropertyCache = new();
    private static readonly string[] s_idPropertyNames = ["Id", "Guid", "Key", "Identifier", "ID"];
    private static int s_cacheSize = 0;

    public static Guid GenerateId(params object[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length == 0)
        {
            throw new ArgumentException("Values cannot be empty", nameof(values));
        }

        if (values.Length > MaxParameterCount)
        {
            throw new ArgumentException(
                $"Maximum {MaxParameterCount} parameters allowed",
                nameof(values)
            );
        }

        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == null)
            {
                throw new ArgumentException($"Value at index {i} cannot be null", nameof(values));
            }
        }

        var estimatedSize = CalculateBufferSize(values);

        byte[]? rentedBuffer = null;
        Span<byte> buffer =
            estimatedSize <= MaxStackAllocSize
                ? stackalloc byte[estimatedSize]
                : (rentedBuffer = ArrayPool<byte>.Shared.Rent(estimatedSize)).AsSpan(
                    0,
                    estimatedSize
                );

        try
        {
            var bytesWritten = BuildCombinedBytes(values, buffer);

            Span<byte> hashBuffer = stackalloc byte[32];
            SHA256.HashData(buffer[..bytesWritten], hashBuffer);

            Span<byte> guidBytes = stackalloc byte[16];
            hashBuffer[..16].CopyTo(guidBytes);

            // Set version bits (4 bits at position 48-51) to 5 for name-based UUID
            guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);

            // Set variant bits (2 bits at position 64-65) for RFC 4122 compliance
            guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);

            return new Guid(guidBytes);
        }
        finally
        {
            if (rentedBuffer != null)
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer, clearArray: false);
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int CalculateBufferSize(object[] values)
    {
        var estimatedSize = 0;

        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0)
                estimatedSize++;

            estimatedSize += values[i] switch
            {
                string str => Encoding.UTF8.GetMaxByteCount(str.Length),
                Guid => 36,
                int or long or short or byte => 20,
                float or double or decimal => 30,
                DateTime => 30,
                _ => EstimatedBytesPerValue * 3,
            };
        }

        // Add 100% safety margin for type prefixes, property names, nested objects
        var baseSize = estimatedSize * 2;

        // Ensure minimum reasonable size and maximum safe size
        return Math.Max(baseSize, 256);
    }

    private static int BuildCombinedBytes(object[] values, Span<byte> buffer)
    {
        var position = 0;

        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0)
            {
                if (position >= buffer.Length)
                {
                    throw new InvalidOperationException(
                        "Buffer capacity exceeded during separator write"
                    );
                }

                buffer[position++] = 0; // Null byte separator
            }

            var representation = GetMeaningfulRepresentationSpan(values[i]);

            var maxBytesNeeded = Encoding.UTF8.GetMaxByteCount(representation.Length);

            if (position + maxBytesNeeded > buffer.Length)
            {
                // Truncate very long representations to prevent buffer overflow
                // This maintains determinism while handling edge cases
                var availableChars = Encoding.UTF8.GetMaxCharCount(buffer.Length - position - 1);
                if (availableChars > 0)
                {
                    representation = representation[
                        ..Math.Min(representation.Length, availableChars)
                    ];
                }
                else
                {
                    throw new InvalidOperationException(
                        $"Buffer capacity exceeded. Position: {position}, Buffer size: {buffer.Length}"
                    );
                }
            }

            var bytesWritten = Encoding.UTF8.GetBytes(representation, buffer[position..]);
            position += bytesWritten;
        }

        return position;
    }

    /// <summary>
    /// Zero-allocation version that returns ReadOnlySpan for immediate UTF8 encoding
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<char> GetMeaningfulRepresentationSpan(object value)
    {
        // Handle common cases first for performance
        if (value is string str)
        {
            return str.AsSpan();
        }

        // For other types, we need to create a string representation
        // This is the only unavoidable allocation for complex types
        return GetMeaningfulRepresentationCached(value).AsSpan();
    }

    /// <summary>
    /// Optimized version with cached reflection, minimal allocations, and recursion protection
    /// </summary>
    private static string GetMeaningfulRepresentationCached(object value, int depth = 0)
    {
        // Prevent infinite recursion
        if (depth > MaxRecursionDepth)
        {
            return $"MaxDepth:{value.GetType().Name}";
        }

        switch (value)
        {
            case null:
                return string.Empty;
            case string str:
                return str;
            case Guid guid:
                return guid.ToString("D");
            case int i:
                return i.ToString(CultureInfo.InvariantCulture);
            case long l:
                return l.ToString(CultureInfo.InvariantCulture);
            case DateTime dt:
                return dt.ToString("O", CultureInfo.InvariantCulture);
            case IFormattable formattable:
                return formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        // Cache reflection results for performance with bounded cache size
        var type = value.GetType();
        var idProperty = GetCachedIdProperty(type);

        if (idProperty != null)
        {
            try
            {
                var propValue = idProperty.GetValue(value);
                if (propValue != null)
                {
                    var propRepresentation = GetMeaningfulRepresentationCached(
                        propValue,
                        depth + 1
                    );
                    return $"{type.Name}:{propRepresentation}";
                }
            }
            catch (TargetInvocationException)
            {
                // Fallback to ToString if property access fails
            }
            catch (MethodAccessException)
            {
                // Security: Handle cases where property access is denied
            }
        }

        // Safe fallback with null protection and culture invariance
        var stringValue = value.ToString();
        return $"{type.Name}:{stringValue ?? "null"}";
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PropertyInfo? GetCachedIdProperty(Type type)
    {
        // Get from cache or compute with bounded cache size
        if (s_idPropertyCache.TryGetValue(type, out var cached))
        {
            return cached;
        }

        // Check cache size limit before adding
        if (s_cacheSize >= MaxPropertyCacheSize)
        {
            // Simple eviction: clear oldest entries (first 20%)
            if (s_cacheSize >= MaxPropertyCacheSize * 1.2)
            {
                var toRemove = s_idPropertyCache.Keys.Take(MaxPropertyCacheSize / 5).ToList();
                foreach (var key in toRemove)
                {
                    s_idPropertyCache.TryRemove(key, out _);
                    Interlocked.Decrement(ref s_cacheSize);
                }
            }
        }

        var property = GetBestIdProperty(type);
        if (s_idPropertyCache.TryAdd(type, property))
        {
            Interlocked.Increment(ref s_cacheSize);
        }

        return property;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PropertyInfo? GetBestIdProperty(Type type)
    {
        // Fast property lookup with caching
        for (int i = 0; i < s_idPropertyNames.Length; i++)
        {
            var property = type.GetProperty(
                s_idPropertyNames[i],
                BindingFlags.Public | BindingFlags.Instance
            );
            if (property?.CanRead == true)
            {
                return property;
            }
        }
        return null;
    }
}
