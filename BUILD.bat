@echo off
title Build Black Rice Gaming Toolkit
dotnet restore
if errorlevel 1 pause & exit /b 1
dotnet build -c Release
pause
