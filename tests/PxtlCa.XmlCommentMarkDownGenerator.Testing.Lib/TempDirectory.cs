namespace PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;

public sealed class TempDirectory : IDisposable {
    public TempDirectory() {
        Path = Directory.CreateTempSubdirectory("XCMG").FullName;
    }

    public string Path { get; }

    public void Dispose() {
        try {
            Directory.Delete(Path, true);
        } catch (IOException) {
        } catch (UnauthorizedAccessException) {
        }
    }
}
