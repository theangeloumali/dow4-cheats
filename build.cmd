@echo off
rem Builds "DoW4 Cheats.exe" with the C# compiler that ships with Windows (.NET Framework 4.x).
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set WPF=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF
set SOURCES=
for /r src %%f in (*.cs) do call set SOURCES=%%SOURCES%% "%%f"
"%CSC%" /nologo /optimize /platform:x64 /target:winexe /out:"DoW4 Cheats.exe" /win32icon:assets\zkidz.ico /resource:assets\zkidz-mark.png,zkidz-mark.png /resource:src\ui\MainWindow.xaml,MainWindow.xaml /resource:assets\zkidz.ico,zkidz.ico /r:System.Xaml.dll /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\WindowsBase.dll" %SOURCES%
exit /b %ERRORLEVEL%
