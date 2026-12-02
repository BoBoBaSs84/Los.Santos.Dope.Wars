using LSDW.Services;

namespace LSDW.Tests.Services;

/// <summary>
/// The atomic write behind every save: the old file must survive until the new one is complete.
/// </summary>
/// <remarks>
/// Each test works in its own temp directory, because tests run in parallel and
/// <c>SaveService</c>'s real path is shared by the whole output directory.
/// </remarks>
[TestClass]
public sealed class SaveServiceTests
{
  private string _directory = string.Empty;

  [TestInitialize]
  public void Initialize()
  {
    _directory = Path.Combine(Path.GetTempPath(), "LSDW.Tests", Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(_directory);
  }

  [TestCleanup]
  public void Cleanup() => Directory.Delete(_directory, true);

  [TestMethod]
  public void WriteAtomic_NoFileYet_CreatesFileWithoutTemp()
  {
    string path = Path.Combine(_directory, "LSDW.sav");

    SaveService.WriteAtomic(path, "new");

    Assert.AreEqual("new", File.ReadAllText(path));
    Assert.IsFalse(File.Exists(path + ".tmp"));
  }

  [TestMethod]
  public void WriteAtomic_FileExists_ReplacesContentWithoutTemp()
  {
    string path = Path.Combine(_directory, "LSDW.sav");
    File.WriteAllText(path, "old");

    SaveService.WriteAtomic(path, "new");

    Assert.AreEqual("new", File.ReadAllText(path));
    Assert.IsFalse(File.Exists(path + ".tmp"));
  }

  [TestMethod]
  public void WriteAtomic_FileLocked_ThrowsAndKeepsOldContent()
  {
    string path = Path.Combine(_directory, "LSDW.sav");
    File.WriteAllText(path, "old");

    using (FileStream _ = new(path, FileMode.Open, FileAccess.Read, FileShare.None))
    {
      Assert.ThrowsExactly<IOException>(() => SaveService.WriteAtomic(path, "new"));
    }

    Assert.AreEqual("old", File.ReadAllText(path));
  }
}
