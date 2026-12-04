namespace BrightFutureSchool.Api;

public static class CsvValidator
{
    public static bool IsValidHeader(string? header)
    {
        return header?.Trim() == "StudentId,FullName,Email,Class";
    }

    public static bool IsValidRow(string line)
    {
        var parts = line.Split(',');
        if (parts.Length != 4) return false;
        var studentId = parts[0].Trim();
        var fullName = parts[1].Trim();
        var email = parts[2].Trim();
        var className = parts[3].Trim();
        if (string.IsNullOrWhiteSpace(studentId) || string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(className)) return false;
        if (!int.TryParse(studentId, out _)) return false;
        if (!email.Contains("@")) return false;
        if (!int.TryParse(className, out _)) return false;
        return true;
    }
}