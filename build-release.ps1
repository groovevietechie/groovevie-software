Write-Host "Building Groovevie Software - Professional Release" -ForegroundColor Green

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path "bin") { Remove-Item -Recurse -Force "bin" }
if (Test-Path "obj") { Remove-Item -Recurse -Force "obj" }
if (Test-Path "publish") { Remove-Item -Recurse -Force "publish" }
if (Test-Path "release") { Remove-Item -Recurse -Force "release" }

New-Item -ItemType Directory -Path "release" -Force | Out-Null
Write-Host "Cleanup completed" -ForegroundColor Green

# Build Release Configuration
Write-Host "Building Release Configuration..." -ForegroundColor Yellow
dotnet build --configuration Release --verbosity minimal
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "Build completed successfully" -ForegroundColor Green

# Publish Self-Contained Executable
Write-Host "Publishing self-contained executable..." -ForegroundColor Yellow
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output "publish/win-x64" --verbosity minimal -p:PublishReadyToRun=false
if ($LASTEXITCODE -ne 0) {
    Write-Host "Publish failed!" -ForegroundColor Red
    exit 1
}
Write-Host "Self-contained executable created" -ForegroundColor Green

# Create portable version
Write-Host "Creating portable version..." -ForegroundColor Yellow
$portableDir = "release/GroovevieSoftware-Portable-v1.0.0"
New-Item -ItemType Directory -Path $portableDir -Force | Out-Null

Copy-Item "publish/win-x64/GroovevieSoftware.exe" -Destination $portableDir
Copy-Item "publish/win-x64/appsettings.json" -Destination $portableDir -ErrorAction SilentlyContinue

"Groovevie Software v1.0.0 - Portable Version

Business Management System for restaurants and service providers.

System Requirements:
- Windows 10 or later (64-bit)
- Internet connection for data sync

How to Run:
1. Double-click GroovevieSoftware.exe
2. Enter your business access code
3. Start managing your business!

Features:
- Real-time order management
- Service booking system
- Business analytics with date filtering
- Professional receipt printing
- Export functionality

Support: TechTasker Solutions
Copyright 2025 TechTasker Solutions. All rights reserved." | Out-File -FilePath "$portableDir/README.txt" -Encoding UTF8

Write-Host "Portable version created" -ForegroundColor Green

# Create ZIP archive
Write-Host "Creating ZIP archive..." -ForegroundColor Yellow
$zipPath = "release/GroovevieSoftware-Portable-v1.0.0.zip"
Compress-Archive -Path $portableDir -DestinationPath $zipPath -Force
Write-Host "ZIP archive created" -ForegroundColor Green

# Get file sizes
$exeSize = [math]::Round((Get-Item "publish/win-x64/GroovevieSoftware.exe").Length / 1MB, 2)
$portableSize = [math]::Round((Get-Item $zipPath).Length / 1MB, 2)

Write-Host ""
Write-Host "BUILD COMPLETED SUCCESSFULLY!" -ForegroundColor Green
Write-Host "Executable Size: $exeSize MB" -ForegroundColor White
Write-Host "Portable Package: $portableSize MB" -ForegroundColor White
Write-Host ""
Write-Host "Release file created: release/GroovevieSoftware-Portable-v1.0.0.zip" -ForegroundColor Cyan
Write-Host ""
Write-Host "Ready for distribution!" -ForegroundColor Green