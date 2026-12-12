using System.Globalization;
using Scorecard.Organizations.Identity;

namespace Scorecard.Organizations.Tests;

/// <summary>Spec 0002, AC-3 — docs/conventions.md, Known traps: Turkish culture casing.</summary>
public sealed class EmailNormalizationTests
{
    [Theory]
    [InlineData("ilker@boreas.com.tr", "ILKER@BOREAS.COM.TR")]
    [InlineData("ILKER@BOREAS.COM.TR", "ilker@boreas.com.tr")]
    [InlineData("  Ilker@Boreas.com.tr ", "ilker@boreas.com.tr")]
    public void AC3_turkish_culture_does_not_change_normalization(string a, string b)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");

            Assert.Equal(AppUser.NormalizeEmail(a), AppUser.NormalizeEmail(b));
            Assert.Equal("ILKER@BOREAS.COM.TR", AppUser.NormalizeEmail(a));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
