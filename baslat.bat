@echo off
chcp 65001 >nul
echo ====================================================
echo   AkademiTakip - Dershane Takip Sistemi Baslatiliyor
echo ====================================================
echo Tarayicida http://localhost:5050 adresi acilacak...
start "" "http://localhost:5050"
dotnet run --urls http://localhost:5050
pause
