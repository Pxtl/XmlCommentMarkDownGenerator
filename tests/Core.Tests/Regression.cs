using System.Text.RegularExpressions;
using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class Regression {
    [Fact]
    public void TestBigVariantXml() {
        var testInput = Helper.GetRegressionTestXml();
        var expectedOutput = Helper.FetchResourceAsString("PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.RegressionBigVariant_output.md");
        Regex normalizeSpace = new(@"\s+", RegexOptions.Compiled);

        var normalizedExpected = normalizeSpace.Replace(expectedOutput, " ");
        var normalizedActual = normalizeSpace.Replace(testInput.ToMarkDown(), " ");
        Assert.Equal(normalizedExpected, normalizedActual);
    }
}
