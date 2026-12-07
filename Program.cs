using System.Text;
using BrightFutureSchool.Api;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/api/upload", async (IFormFile file) =>
{
    if (file == null || file.Length == 0)
        return Results.Problem("No file uploaded.", statusCode: 400);

    using var reader = new StreamReader(file.OpenReadStream());
    var header = await reader.ReadLineAsync();
    if (!CsvValidator.IsValidHeader(header))
        return Results.Problem("Invalid header. Expected: StudentId,FullName,Email,Class", statusCode: 400);

    int totalRows = 0, importedCount = 0, errorCount = 0;
    var errors = new List<object>();

    string? line;
    while ((line = await reader.ReadLineAsync()) != null)
    {
        if (string.IsNullOrWhiteSpace(line)) continue;
        totalRows++;
        if (!CsvValidator.IsValidRow(line))
{
    errorCount++;
    errors.Add(new { row = totalRows, error = "Invalid row data" });
    continue;
}
        var parts = line.Split(',');
        if (parts.Length != 4)
        {
            errorCount++;
            errors.Add(new { row = totalRows, error = "Expected 4 columns" });
            continue;
        }
        var studentId = parts[0].Trim();
        var fullName = parts[1].Trim();
        var email = parts[2].Trim();
        var className = parts[3].Trim();
        if (string.IsNullOrWhiteSpace(studentId) || string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(className) ||
            !int.TryParse(studentId, out _) || !email.Contains("@") || !int.TryParse(className, out _))
        {
            errorCount++;
            errors.Add(new { row = totalRows, error = "Invalid row data" });
            continue;
        }
        importedCount++;
    }

    return Results.Ok(new { totalRows, importedCount, errorCount, errors });
}).DisableAntiforgery();

app.Run();

public partial class Program { }