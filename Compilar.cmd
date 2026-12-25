@echo off
rem Compila Capturas.exe con el compilador que ya trae Windows. "Compilar.cmd pruebas" compila y ejecuta tambien las pruebas.
cd /d "%~dp0"
set "C=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%C%" /nologo /codepage:65001 /target:winexe /optimize+ /win32icon:Capturas.ico /out:Capturas.exe Capturas.cs || exit /b 1
echo Listo / Done: Capturas.exe
if /i not "%~1"=="pruebas" exit /b 0
"%C%" /nologo /codepage:65001 /r:Capturas.exe /out:Prueba.exe pruebas\Prueba.cs || exit /b 1
.\Prueba.exe pruebas\prueba
