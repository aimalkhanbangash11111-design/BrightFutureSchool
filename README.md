# Bright Future School - Student Upload API

## This step
What changed: Added automated xUnit tests in BrightFutureSchool.Tests for CSV validation. Fixed supervisor feedback - Criterion A.
Run: dotnet test BrightFutureSchool.Tests

## Run
dotnet run

## Endpoint
POST /api/upload - Upload students.csv file

## Test Result
totalRows: 5
importedCount: 4
errorCount: 1

## Decision
Valid rows import hoti hain, invalid rows error me count hoti hain.

## Tests
Automated tests - no manual curl.

Command:
dotnet test BrightFutureSchool.Tests

Output:
Passed! - Failed: 0, Passed: 2, Skipped: 0, Total: 2

Test 1 - GoodUpload_ReturnsOk: PASS - POST /api/upload with valid CSV returns 200 and importedCount
Test 2 - BadUpload_ReturnsBadRequest: PASS - POST /api/upload with invalid header returns 400 with ProblemDetails (title + detail)

Decision: CSV is validated in CsvValidator.cs for header and row data, and Program.cs returns ProblemDetails for each bad case.