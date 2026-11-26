@echo off
rem ---------------------------------------------------------------------------
rem  Vidtuber (C#) build script
rem
rem  Usage:
rem     build.cmd            Release build  -> src\Vidtuber\bin\Release\
rem     build.cmd debug      Debug build    -> src\Vidtuber\bin\Debug\
rem     build.cmd publish    Single-file publish (needs .NET 8 Desktop Runtime
rem                          on the target machine) -> dist\
rem     build.cmd clean      Remove bin, obj and dist folders
rem ---------------------------------------------------------------------------
setlocal
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] .NET SDK not found. Install it from: https://dotnet.microsoft.com/download
    exit /b 1
)

set "MODE=%~1"
if "%MODE%"=="" set "MODE=release"

if /i "%MODE%"=="clean" goto :clean
if /i "%MODE%"=="publish" goto :publish
if /i "%MODE%"=="debug" (
    set "CONFIG=Debug"
) else (
    set "CONFIG=Release"
)

echo === Vidtuber build (%CONFIG%) ===
dotnet build Vidtuber.sln -c %CONFIG% -nologo
if errorlevel 1 goto :fail
echo.
echo Done: src\Vidtuber\bin\%CONFIG%\net8.0-windows\Vidtuber.exe
exit /b 0

:publish
echo === Vidtuber publish (Release, win-x64, single file) ===
dotnet publish src\Vidtuber\Vidtuber.csproj -c Release -r win-x64 --self-contained false ^
    -p:PublishSingleFile=true -p:DebugType=None -o dist -nologo
if errorlevel 1 goto :fail
if not exist dist\bin mkdir dist\bin
echo.
echo Done: dist\Vidtuber.exe
echo Copy yt-dlp.exe, ffmpeg.exe and ffprobe.exe into the dist\bin folder.
exit /b 0

:clean
echo === Clean ===
if exist src\Vidtuber\bin rmdir /s /q src\Vidtuber\bin
if exist src\Vidtuber\obj rmdir /s /q src\Vidtuber\obj
if exist dist rmdir /s /q dist
echo Done.
exit /b 0

:fail
echo.
echo [ERROR] Build failed.
exit /b 1
