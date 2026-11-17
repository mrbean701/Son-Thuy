@echo off
setlocal
echo ============================================
echo  Unity Hub + Unity 6 LTS 6000.0.64f1
echo  (can quyen Administrator)
echo ============================================
echo.

set HUB=%USERPROFILE%\Downloads\UnityHubSetup-x64.exe
set EDITOR=%USERPROFILE%\Downloads\UnitySetup64-6000.0.64f1.exe

if not exist "%HUB%" (
  echo [LOI] Khong thay %HUB%
  pause
  exit /b 1
)
if not exist "%EDITOR%" (
  echo [LOI] Khong thay %EDITOR%
  pause
  exit /b 1
)

echo [1/2] Cai Unity Hub...
start /wait "" "%HUB%" /S

echo [2/2] Cai Unity Editor (co the mat 5-10 phut)...
start /wait "" "%EDITOR%" /S /D=E:\Unity\6000.0.64f1

echo.
if exist "E:\Unity\6000.0.64f1\Unity.exe" (
  echo [OK] Unity Editor: E:\Unity\6000.0.64f1\Unity.exe
) else (
  echo [LOI] Khong thay Unity.exe sau khi cai. Xem lai UAC hoac chay lai voi quyen admin.
)

echo.
echo Xong. Mo Unity Hub de dang nhap license Personal.
pause
