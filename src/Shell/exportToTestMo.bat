@echo off
echo ========================================
echo Running ALL tests and uploading to Testmo
echo ========================================
 
REM Set environment variables
set NODE_TLS_REJECT_UNAUTHORIZED=0
set "TESTMO_TOKEN=testmo_api_eyJpdiI6IkxoRm12UTVOaW9JYlFueEFOeDRHaXc9PSIsInZhbHVlIjoiYXpLRnFoZkV2dVNJRFBXUmxERFRTTEdkbVBPWnpiSEFMc1JhNTNHRVpkd1VvMDFiVFlhcWJPZjVXanNvZERoZyIsIm1hYyI6IjdmYTVkMzFmMWZkOWQxYzQyMWUxM2VhZDIwYzI3NDNjMjlhZGQ5ZDAxZmQwMWU1YmRkNjQ2OTE0NDQyZDE1NWUiLCJ0YWciOiIifQ=="
 
REM Clean old XML files from known locations
if exist "src\Tests\AllTests.xml" del /q "src\Tests\AllTests.xml"
if exist "src\Tests\src\Tests\TestResults\AllTests.xml" del /q "src\Tests\src\Tests\TestResults\AllTests.xml"
if exist "AllTests.xml" del /q "AllTests.xml"
 
REM Build the project
echo Building project...
dotnet build src\Tests\Tests.csproj --configuration Release --no-incremental
 
REM Run ALL tests and generate JUnit XML report
echo Running all tests...AQUI HACIENDO UNA PRUEBA
REM dotnet test src\Tests\Tests.csproj --logger:"junit;LogFilePath=AllTests.xml"
 
REM Verify file was created
if exist "src\Tests\AllTests.xml" (
    echo XML file created successfully
    echo Uploading results to Testmo...
    testmo automation:run:submit --instance "https://alsac.testmo.net" --project-id 54 --name "Selenium Raffle All Tests - %date% %time%" --source "selenium-raffle-tests" --results "src\Tests\AllTests.xml"
) else (
    echo ERROR: XML file not found
    echo Searching for XML files...
    dir /s AllTests.xml
)
 
echo ========================================
echo Process completed
echo ========================================
pause