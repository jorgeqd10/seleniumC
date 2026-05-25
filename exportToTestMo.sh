#!/bin/bash
echo "========================================"
echo "Running ALL tests and uploading to Testmo"
echo "========================================"
 
# Set environment variables
export NODE_TLS_REJECT_UNAUTHORIZED=0
export "TESTMO_TOKEN=testmo_api_eyJpdiI6IkxoRm12UTVOaW9JYlFueEFOeDRHaXc9PSIsInZhbHVlIjoiYXpLRnFoZkV2dVNJRFBXUmxERFRTTEdkbVBPWnpiSEFMc1JhNTNHRVpkd1VvMDFiVFlhcWJPZjVXanNvZERoZyIsIm1hYyI6IjdmYTVkMzFmMWZkOWQxYzQyMWUxM2VhZDIwYzI3NDNjMjlhZGQ5ZDAxZmQwMWU1YmRkNjQ2OTE0NDQyZDE1NWUiLCJ0YWciOiIifQ=="
 
# Clean old XML files from known locations
rm -f src/Tests/AllTests.xml
rm -f src/Tests/src/Tests/TestResults/AllTests.xml
rm -f AllTests.xml
 
# Build the project
echo "Building project..."
dotnet build src/Tests/Tests.csproj --configuration Release --no-incremental
 
# Run ALL tests and generate JUnit XML report
#echo "Running all tests..."
#dotnet test src/Tests/Tests.csproj --logger:"junit;LogFilePath=AllTests.xml"

# Run ONLY Filter tests using Category trait
echo "Running only Filter tests..."
dotnet test src/Tests/Tests.csproj \
    --filter "Category=FilterTests" \
    --logger "junit;LogFilePath=AllTests.xml"
 
# Verify file was created
if [ -f "src/Tests/AllTests.xml" ]; then
    echo "XML file created successfully"
    echo "Uploading results to Testmo...version 2"
    testmo automation:run:submit \
        --instance "https://alsac.testmo.net" \
        --project-id 54 \
        --name "Selenium Raffle All Tests - $(date)" \
        --source "selenium-raffle-tests" \
        --results "src/Tests/AllTests.xml"
else
    echo "ERROR: XML file not found"
    echo "Searching for XML files..."
    find . -name "AllTests.xml" -type f
fi
 
echo "========================================"
echo "Process completed"
echo "========================================"