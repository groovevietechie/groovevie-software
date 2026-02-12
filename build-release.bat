@echo off
title Groovevie Software - Professional Build
echo.
echo ========================================
echo  Groovevie Software - Professional Build
echo ========================================
echo.
echo This will create a professional release build...
echo.
pause

echo.
echo Running PowerShell build script...
powershell -ExecutionPolicy Bypass -File "build-release.ps1"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo  BUILD COMPLETED SUCCESSFULLY!
    echo ========================================
    echo.
    echo Check the 'release' folder for distribution files.
    echo.
) else (
    echo.
    echo ========================================
    echo  BUILD FAILED!
    echo ========================================
    echo.
    echo Please check the error messages above.
    echo.
)

pause