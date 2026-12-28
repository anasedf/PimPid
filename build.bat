@echo off
cd /d "%~dp0"
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
rem PimPid.ico is committed; to change it, see tools\IconGen.cs
%CSC% /nologo /codepage:65001 /target:winexe /optimize /win32icon:PimPid.ico /out:PimPid.exe src\*.cs || goto fail
echo Built PimPid.exe
exit /b 0
:fail
echo BUILD FAILED
exit /b 1
