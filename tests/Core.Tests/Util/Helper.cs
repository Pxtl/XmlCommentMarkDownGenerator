using System.Reflection;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;

public static class Helper {
    public static string FetchResourceAsString(string resourceName) {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(resourceName);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static string GetRegressionTestXml() {
        var inputResourceName = "PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.RegressionBigVariant_input.xml";
        return FetchResourceAsString(inputResourceName);
    }
}
