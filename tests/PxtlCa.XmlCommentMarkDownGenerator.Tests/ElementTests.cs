using System.Text.RegularExpressions;
using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Tests;

public class ElementTests
{
    private static readonly Regex NormalizeSpace = new(@"\s+", RegexOptions.Compiled);

    [Fact]
    public void ElementPara()
    {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Tests.ElementPara_input.xml";
        var testInput = Helper.FetchResourceAsString(inputResourceName);

        var testOutput = NormalizeSpace.Replace(testInput.ToMarkDown(), " ");
        //TODO: better test here
    }

    [Fact]
    public void ElementC()
    {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Tests.ElementC_input.xml";
        var testInput = Helper.FetchResourceAsString(inputResourceName);

        var testOutput = NormalizeSpace.Replace(testInput.ToMarkDown(), " ");
        Assert.Contains("`code tag c`", testOutput);
    }

    [Fact]
    public void ElementParam()
    {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Tests.ElementParam_input.xml";
        var testInput = Helper.FetchResourceAsString(inputResourceName);

        var testOutput = NormalizeSpace.Replace(testInput.ToMarkDown(), " ");
    }
}
