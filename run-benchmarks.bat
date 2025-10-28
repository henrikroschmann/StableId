@echo off
setlocal enabledelayedexpansion

echo 🚀 StableId Benchmark Runner
echo ================================

:: Check if we're in the right directory
if not exist "StableId.sln" (
    echo ❌ Please run this script from the StableId root directory
    exit /b 1
)

:: Set default suite
set "SUITE=%1"
if "%SUITE%"=="" set "SUITE=all"

echo 🔨 Building benchmark project...
cd benchmarks\StableId.Benchmarks
dotnet build -c Release --verbosity quiet >nul 2>&1
if errorlevel 1 (
    echo ❌ Build failed
    exit /b 1
)
echo ✅ Build successful

echo 📊 Running benchmarks: %SUITE%
if "%SUITE%"=="all" (
    dotnet run -c Release
) else (
    dotnet run -c Release -- %SUITE%
)

if errorlevel 1 (
    echo ❌ Benchmarks failed
) else (
    echo ✅ Benchmarks completed successfully
    echo 📁 Results saved to: BenchmarkDotNet.Artifacts
)

echo.
echo 🎯 Benchmark run complete!
pause