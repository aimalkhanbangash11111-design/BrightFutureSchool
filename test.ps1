# Test 1 - Valid CSV - should import 4
curl.exe -F "file=@students.csv" http://localhost:5242/api/upload

# Test 2 - Invalid CSV - wrong header - should return ProblemDetails error
curl.exe -F "file=@bad.csv" http://localhost:5242/api/upload
