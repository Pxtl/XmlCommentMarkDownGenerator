using System.Text.RegularExpressions;
using System.Xml;
using PxtlCa.XmlCommentMarkDownGenerator;
using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class UnexpectedElement {
    [Fact]
    public void TestUnexpectedElementError() {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.UnexpectedElement_input.xml";
        var testInput = Helper.FetchResourceAsString(inputResourceName);

        //exception thrown below
        Assert.Throws<XmlException>(() => testInput.ToMarkDown());
    }

    [Fact]
    public void TestUnexpectedElementWarning() {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.UnexpectedElement_input.xml";
        Regex normalizeSpace = new(@"\s+", RegexOptions.Compiled);
        var testInput = Helper.FetchResourceAsString(inputResourceName);
        var warningLogger = new TestWarningLogger();
        var context = new ConversionContext {
            UnexpectedTagAction = UnexpectedTagActionEnum.Warn,
            WarningLogger = warningLogger
        };

        var testOutput = normalizeSpace.Replace(testInput.ToMarkDown(context), " ");
        Assert.Contains(warningLogger.WarningList, w => w.Contains("Unknown element type"));
    }

    [Fact]
    public void TestUnexpectedElementAccept() {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.UnexpectedElement_input.xml";
        var testInput = Helper.FetchResourceAsString(inputResourceName);
        var warningLogger = new TestWarningLogger();
        var context = new ConversionContext {
            UnexpectedTagAction = UnexpectedTagActionEnum.Accept,
            WarningLogger = warningLogger
        };

        var testOutput = testInput.ToMarkDown(context);

        Assert.Empty(warningLogger.WarningList);
        Assert.Contains("The TestType type.", testOutput);
    }
}
