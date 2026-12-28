@echo off
setlocal
cd /d "%~dp0"
if not exist bin mkdir bin
set "compiler=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" set "compiler=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%compiler%" /nologo /codepage:65001 /r:System.Web.Extensions.dll /r:System.Data.dll /target:winexe /out:bin\QuickGoogle.exe src\*.cs
exit /b %errorlevel%
