@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
title Black Rice Gaming Toolkit - 一鍵安裝

echo ================================================
echo Black Rice Gaming Toolkit Ultimate
echo 一鍵安裝、編譯及建立桌面捷徑
echo ================================================
echo.

net session >nul 2>&1
if not %errorlevel%==0 (
  echo 請右鍵本檔案，選擇「以系統管理員身分執行」。
  pause
  exit /b 1
)

where dotnet >nul 2>&1
if not %errorlevel%==0 (
  echo 未偵測到 .NET SDK，正在嘗試安裝...
  where winget >nul 2>&1
  if not %errorlevel%==0 (
    echo 無法找到 winget。
    echo 請先從 Microsoft Store 安裝「App Installer」，之後再執行本檔案。
    pause
    exit /b 1
  )
  winget install --id Microsoft.DotNet.SDK.8 --exact --accept-package-agreements --accept-source-agreements
  if not %errorlevel%==0 (
    echo .NET SDK 安裝失敗。
    pause
    exit /b 1
  )
  set "PATH=%PATH%;C:\Program Files\dotnet"
)

echo.
echo 正在還原套件...
dotnet restore
if not %errorlevel%==0 goto :fail

echo.
echo 正在建立 Windows x64 單一執行檔...
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
if not %errorlevel%==0 goto :fail

set "PUB=%~dp0bin\Release\net8.0-windows\win-x64\publish"
set "EXE=%PUB%\BlackRiceGamingToolkit.exe"
if not exist "%EXE%" goto :fail

powershell -NoProfile -ExecutionPolicy Bypass -Command "$s=(New-Object -COM WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Desktop')+'\Black Rice Gaming Toolkit.lnk');$s.TargetPath='%EXE%';$s.WorkingDirectory='%PUB%';$s.IconLocation='%EXE%,0';$s.Save()"

echo.
echo ================================================
echo 完成！桌面已建立捷徑：
echo Black Rice Gaming Toolkit
echo ================================================
echo.
start "" "%EXE%"
pause
exit /b 0

:fail
echo.
echo 建立失敗。請將畫面影相傳畀我。
pause
exit /b 1
