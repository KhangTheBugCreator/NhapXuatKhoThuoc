@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Sua loi ket noi SQL Server - Quan Ly Kho Thuoc
echo ============================================================
echo   SUA LOI KET NOI SQL SERVER  (.\SQLEXPRESS)
echo ============================================================
echo.

rem 1) Khoi dong dich vu SQL Server Express neu chua chay
sc query "MSSQL$SQLEXPRESS" | findstr /i "RUNNING" >nul
if errorlevel 1 (
    echo [1/3] Dich vu SQL Server ^(SQLEXPRESS^) chua chay - dang khoi dong...
    net start "MSSQL$SQLEXPRESS" >nul 2>&1
    if errorlevel 1 (
        echo       KHONG khoi dong duoc. Hay mo Services ^(services.msc^) va khoi dong "SQL Server ^(SQLEXPRESS^)" bang tay.
    ) else (
        echo       Da khoi dong SQL Server ^(SQLEXPRESS^).
    )
) else (
    echo [1/3] SQL Server ^(SQLEXPRESS^) dang chay.
)

rem 2) Dat muc integrity Medium cho thu muc du an va thu muc build
rem    (Neu thu muc du an bi dat Low, exe chay o Low integrity se khong ket noi duoc SQL Server)
echo [2/3] Dat muc bao mat Medium cho thu muc du an va thu muc build...
icacls "%~dp0" /setintegritylevel "(OI)(CI)Medium" >nul 2>&1
icacls "%~dp0QuanLyKhoThuoc\bin" /setintegritylevel "(OI)(CI)Medium" >nul 2>&1
icacls "%~dp0QuanLyKhoThuoc\obj" /setintegritylevel "(OI)(CI)Medium" >nul 2>&1
echo       Da xu ly. Neu van loi, hay chuot phai file nay - Run as administrator.

rem 3) Kiem tra ket noi CSDL
echo [3/3] Kiem tra ket noi CSDL QL_KhoThuocPhongKham...
where sqlcmd >nul 2>&1
if errorlevel 1 (
    echo       Khong thay sqlcmd - bo qua kiem tra. Hay chay lai ung dung.
) else (
    sqlcmd -S ".\SQLEXPRESS" -E -d QL_KhoThuocPhongKham -l 5 -Q "SELECT 1" >nul 2>&1
    if errorlevel 1 (
        echo       KHONG ket noi duoc CSDL. Hay kiem tra da chay database.sql trong SSMS chua.
    ) else (
        echo       Ket noi CSDL thanh cong.
    )
)
echo.
echo Hoan tat. Hay chay lai QuanLyKhoThuoc.exe va dang nhap.
echo.
if /i not "%~1"=="--no-pause" pause
