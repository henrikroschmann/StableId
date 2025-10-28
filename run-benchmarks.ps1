#!/usr/bin/env pwsh

# StableId Benchmark Runner Script
# Usage: ./run-benchmarks.ps1 [suite] [dry-run]

param(
    [string]$Suite = "all",
    [switch]$DryRun = $false,
    [switch]$Quick = $false
)

$benchmarkPath = "benchmarks/StableId.Benchmarks"

Write-Host "🚀 StableId Benchmark Runner" -ForegroundColor Green
Write-Host "================================" -ForegroundColor Green

# Check if we're in the right directory
if (-not (Test-Path "StableId.sln")) {
    Write-Host "❌ Please run this script from the StableId root directory" -ForegroundColor Red
    exit 1
}

# Build the benchmark project
Write-Host "🔨 Building benchmark project..." -ForegroundColor Yellow
Push-Location $benchmarkPath
try {
    dotnet build -c Release --verbosity quiet | Out-Null
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Build failed" -ForegroundColor Red
        exit 1
    }
    Write-Host "✅ Build successful" -ForegroundColor Green
} finally {
    Pop-Location
}

# Prepare benchmark arguments
$benchmarkArgs = @("-c", "Release")
if ($Suite -ne "all") {
    $benchmarkArgs += "--"
    $benchmarkArgs += $Suite
}

if ($DryRun) {
    $benchmarkArgs += "--dry"
}

if ($Quick) {
    $benchmarkArgs += "--job", "short"
}

# Run benchmarks
Write-Host "📊 Running benchmarks: $Suite" -ForegroundColor Yellow
if ($DryRun) {
    Write-Host "🧪 DRY RUN MODE - No actual benchmarking" -ForegroundColor Cyan
}

Push-Location $benchmarkPath
try {
    Write-Host "Command: dotnet run $($benchmarkArgs -join ' ')" -ForegroundColor Gray
    & dotnet run @benchmarkArgs
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Benchmarks completed successfully" -ForegroundColor Green
    } else {
        Write-Host "❌ Benchmarks failed with exit code $LASTEXITCODE" -ForegroundColor Red
    }
} finally {
    Pop-Location
}

# Display results location
if (-not $DryRun) {
    $resultsPath = Join-Path $benchmarkPath "BenchmarkDotNet.Artifacts"
    if (Test-Path $resultsPath) {
        Write-Host "📁 Results saved to: $resultsPath" -ForegroundColor Cyan
    }
}

Write-Host "`n🎯 Benchmark run complete!" -ForegroundColor Green