@echo off
setlocal enabledelayedexpansion
 
echo =========================================================
echo	Updating Dataverse Shared Proxies
echo =========================================================
echo.
 
:: --- Define key paths ---
set "SERVICE_URL=https://org1947be07.crm8.dynamics.com"
set OUTPUT_DIR=..\DataverseModels
 
:: --- DIRECT TABLE DEFINITION ---
:: List your table logical names here, separated by a comma (no spaces)
set "TABLES=arp_otpreport,arp_aircraftmodel,arp_flight,arp_iatacode,arp_parkingstand,arp_aircrafttailnumber,arp_task"
 
 
:: --- Check for PAC CLI (Remains the same) ---
where pac >nul 2>nul
if %errorlevel% neq 0 (
    echo.
    echo Microsoft Power Platform CLI not found.
    echo Please install it using:
    echo   dotnet tool install -g Microsoft.PowerPlatform.Cli
    pause
    exit /b
)
 
:: --- (The old tables.txt check and reading loop are removed) ---
 
echo.
echo =========================================================
echo Connecting to Dataverse: %SERVICE_URL%
echo =========================================================
echo.
 
:: --- Authenticate interactively (Remains the same) ---
echo Running interactive authentication and setting profile...
CALL pac auth create --environment "%SERVICE_URL%" -n "dataverse_auth"
if %errorlevel% neq 0 (
    echo.
    echo Authentication failed. Please check your credentials or connection.
    pause
    exit /b
)
echo Successfully authenticated and created profile "dataverse_auth".
 
echo.
echo =========================================================
echo Generating or updating proxy classes for tables:
echo %TABLES%
echo =========================================================
echo.
echo ATTEMPTING TO RUN PAC MODELBUILDER BUILD...
 
:: --- Generate or update proxies (Remains the same) ---
pac modelbuilder build --environment "%SERVICE_URL%" --outdirectory "%OUTPUT_DIR%" --entitynamesfilter %TABLES% --emitfieldsclasses
 
if %errorlevel% neq 0 (
    echo.
    echo Failed to generate or update Dataverse models.
    pause
    exit /b
)
 
echo.
echo Dataverse Shared Proxies successfully updated at %OUTPUT_DIR%
echo =========================================================
pause
endlocal