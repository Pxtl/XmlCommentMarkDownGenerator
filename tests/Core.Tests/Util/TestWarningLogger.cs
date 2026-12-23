using PxtlCa.XmlCommentMarkDownGenerator;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;

public class TestWarningLogger : IWarningLogger {
    public List<string> WarningList { get; private set; } = new List<string>();
    public void LogWarning(string warning) {
        WarningList.Add(warning);
    }
}
