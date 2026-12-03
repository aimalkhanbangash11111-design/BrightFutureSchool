# Bright Future School - Student Upload API
## This step
What changed: Added Tests section in README with test output as text. Fixed supervisor feedback - Test 1 Valid CSV and Test 2 Invalid CSV now documented.
Run: dotnet run
Then test with: .\test.ps1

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

Test 1 - Valid CSV (students.csv):

* Command: curl.exe -F "file=@students.csv" http://localhost:5242/api/upload
* Result: totalRows 5, importedCount 4, errorCount 1
* Failed row: Line 6, reason Missing StudentId
* Status: PASS - main path works

Test 2 - Invalid CSV (bad.csv):

* Command: curl.exe -F "file=@bad.csv" http://localhost:5242/api/upload
* Result: title Invalid CSV header, status 400, detail First line must be StudentId,FullName,Class,Section
* Status: PASS - failure path returns ProblemDetails

Decision: CSV is validated in Program.cs for file type, size and header, and returns ProblemDetails for each bad case.

\## Tests

Test 1 - Valid CSV (students.csv):

\- Result: totalRows 5, importedCount 4, errorCount 1

\- Failed row: Line 6, reason Missing StudentId

\- Status: PASS - main path works



Test 2 - Invalid CSV (bad.csv):

\- Result: title Invalid CSV header, status 400, detail First line must be StudentId,FullName,Class,Section

\- Status: PASS - failure path returns ProblemDetails



Decision: CSV is validated in Program.cs for file type, size and header, and returns ProblemDetails for each bad case.<Configuration>

&#x20; <Add OfficeClientEdition="64" Channel="Current">

&#x20;   <Product ID="VisioProRetail">

&#x20;     <Language ID="en-us" />

&#x20;   </Product>

&#x20; </Add>

</Configuration>

