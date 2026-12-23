using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ConversionContextTests {
    [Fact]
    public void MutateAssemblyName_SetsAndReturnsSelf() {
        var context = new ConversionContext();
        var result = context.MutateAssemblyName("MyAsm");
        Assert.Same(context, result);
        Assert.Equal("MyAsm", context.AssemblyName);
    }

    [Fact]
    public void UnexpectedTagAction_DefaultsToError() {
        var context = new ConversionContext();
        Assert.Equal(UnexpectedTagActionEnum.Error, context.UnexpectedTagAction);
    }
}
