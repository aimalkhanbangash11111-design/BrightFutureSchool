using BrightFutureSchool.Api;

namespace BrightFutureSchool.Tests;

public class UnitTest1
{
    [Fact]
    public void ValidCsv_ReturnsTrue()
    {
        Assert.True(CsvValidator.IsValidHeader("StudentId,FullName,Email,Class"));
        Assert.True(CsvValidator.IsValidRow("1,Ali Khan,ali@test.com,5"));
    }

    [Fact]
    public void InvalidCsv_ReturnsFalse()
    {
        Assert.False(CsvValidator.IsValidHeader("Wrong,Header"));
        Assert.False(CsvValidator.IsValidRow("Ali,ali@test.com"));
        Assert.False(CsvValidator.IsValidRow("1,Ali Khan,ali-test-com,5"));
    }
}