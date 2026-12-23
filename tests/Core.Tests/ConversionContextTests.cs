using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ConversionContextTests {
    [Fact]
    public void UnexpectedTagAction_DefaultsToError() {
        var context = new ConversionContext();
        Assert.Equal(UnexpectedTagActionEnum.Error, context.UnexpectedTagAction);
    }
}
