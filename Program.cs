var builder = WebApplication.CreateBuilder(args);

// Swagger on karo taake browser me test kar sako
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Ye hamara main kaam hai - CSV Upload Endpoint
app.MapPost("/api/upload", async (IFormFile? file) =>
{
    // 1. Agar file hi nahi bheji
    if (file == null || file.Length == 0)
    {
        return Results.Problem(
            title: "No file uploaded",
            detail: "Please upload a .csv file in 'file' field.",
            statusCode: 400);
    }

    // 2. Sirf .csv file allowed hai
    if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
    {
        return Results.Problem(
            title: "Invalid file type",
            detail: "Only .csv files are allowed.",
            statusCode: 400);
    }

    // 3. File zyada bari nahi honi chahiye - 5 MB limit
    if (file.Length > 5 * 1024 * 1024)
    {
        return Results.Problem(
            title: "File too large",
            detail: "File must be less than 5 MB.",
            statusCode: 400);
    }

    var imported = new List<object>();
    var errors = new List<object>();
    int lineNumber = 0;

    using var reader = new StreamReader(file.OpenReadStream());
    string? header = await reader.ReadLineAsync();
    lineNumber++;

    // 4. Header check karo - sahi columns hone chahiye
    if (header == null || header.Trim() != "StudentId,FullName,Class,Section")
    {
        return Results.Problem(
            title: "Invalid CSV header",
            detail: "First line must be: StudentId,FullName,Class,Section",
            statusCode: 400);
    }

    // 5. Har line parho
    while (await reader.ReadLineAsync() is { } line)
    {
        lineNumber++;
        if (string.IsNullOrWhiteSpace(line)) continue;

        var parts = line.Split(',');

        if (parts.Length != 4 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        {
            errors.Add(new { line = lineNumber, lineText = line, reason = "Missing StudentId or FullName, or wrong columns" });
            continue;
        }

        imported.Add(new
        {
            StudentId = parts[0].Trim(),
            FullName = parts[1].Trim(),
            Class = parts[2].Trim(),
            Section = parts[3].Trim()
        });
    }

    // 6. Result wapis bhejo
    return Results.Ok(new
    {
        fileName = file.FileName,
        totalRows = imported.Count + errors.Count,
        importedCount = imported.Count,
        errorCount = errors.Count,
        imported = imported,
        errors = errors
    });
})
.DisableAntiforgery()
.WithName("UploadCsv")
.WithOpenApi();

app.Run();