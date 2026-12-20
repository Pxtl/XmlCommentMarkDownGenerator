using System.Text.RegularExpressions;
using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Tests;

public class Regression
{
    [Fact]
    public void TestBigVariantXml()
    {
        var testInput = Helper.GetRegressionTestXml();
        var expectedOutput = Helper.FetchResourceAsString("PxtlCa.XmlCommentMarkDownGenerator.Tests.RegressionBigVariant_output.md");
        Regex normalizeSpace = new(@"\s+", RegexOptions.Compiled);

        var normalizedExpected = normalizeSpace.Replace(expectedOutput, " ");
        var normalizedActual = normalizeSpace.Replace(testInput.ToMarkDown(), " ");
        Assert.Equal(normalizedExpected, normalizedActual);
    }
}
