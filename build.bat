@echo off
setlocal

set "CSC="
if exist "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" (
    set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
) else if exist "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" (
    set "CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
) else (
    for /f "delims=" %%I in ('where csc 2^>nul') do (
        if not defined CSC set "CSC=%%I"
    )
)

if not defined CSC (
    echo Khong tim thay trinh bien dich C# (csc.exe). Vui long cai dat .NET Framework 4.x Developer Pack hoac kiem tra PATH.
    exit /b 1
)

echo Su dung trinh bien dich: %CSC%
echo Dang bien dich KeyboardSound.exe...
"%CSC%" /nologo /codepage:65001 /target:winexe /optimize+ /r:System.Core.dll /out:"%~dp0KeyboardSound.exe" "%~dp0KeyboardSound.cs"
if %errorlevel% neq 0 (
    echo Bien dich that bai!
    exit /b %errorlevel%
)

echo Bien dich thanh cong: %~dp0KeyboardSound.exe
endlocal
