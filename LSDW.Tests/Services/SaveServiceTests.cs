using LSDW.Abstractions;
using LSDW.Activities;
using LSDW.Core;
using LSDW.Dealers;
using LSDW.Drugs;
using LSDW.Events;
using LSDW.Leveling;
using LSDW.Persistence;
using LSDW.Services;
using LSDW.Tests.Fakes;

using Moq;

namespace LSDW.Tests.Services;

/// <summary>
/// The guards that keep a save from being lost: the atomic write, which must leave the old file
/// intact until the new one is complete, and the refusal to save over a file that did not load.
/// </summary>
/// <remarks>
/// Each <c>WriteAtomic</c> test works in its own temp directory, because tests run in parallel
/// and the locked-file case needs a real disk. The load tests mock <see cref="IFileProvider"/>
/// and touch no disk at all.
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

    SaveService.WriteAtomic(new FileProvider(), path, "new");

    Assert.AreEqual("new", File.ReadAllText(path));
    Assert.IsFalse(File.Exists(path + ".tmp"));
  }

  [TestMethod]
  public void WriteAtomic_FileExists_ReplacesContentWithoutTemp()
  {
    string path = Path.Combine(_directory, "LSDW.sav");
    File.WriteAllText(path, "old");

    SaveService.WriteAtomic(new FileProvider(), path, "new");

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
      Assert.ThrowsExactly<IOException>(() => SaveService.WriteAtomic(new FileProvider(), path, "new"));
    }

    Assert.AreEqual("old", File.ReadAllText(path));
  }

  [TestMethod]
  public void Load_UnreadableSave_SaveRequestedLeavesFileUntouched()
  {
    Mock<IFileProvider> files = new();
    files.Setup(f => f.Exists(It.IsAny<string>())).Returns(true);
    files.Setup(f => f.ReadAllText(It.IsAny<string>())).Returns("not a save file");

    EventService events = new();
    FakeNotificationService notifications = new();
    Progression progression = new(events);
    List<DrugDealer> dealers = [];
    PlayerStats stats = new(events);
    SaveService save = new(
      events,
      notifications,
      files.Object,
      dealers,
      new DealerMarket(notifications, dealers, progression),
      new TacoProperty(events, notifications, new FakeAudioProvider(), new FakePlayerMoney()),
      stats,
      progression,
      new PlayerStash(),
      _directory);

    save.Load();
    events.Publish(new SaveRequestedEvent());

    Assert.IsFalse(stats.LoadSuccessful);
    Assert.HasCount(1, notifications.Tickers);
    // Only the two reads: no write, replace or move, so the file on disk stays byte-identical.
    files.Verify(f => f.Exists(Path.Combine(_directory, SaveFile.FileName)), Times.Once);
    files.Verify(f => f.ReadAllText(Path.Combine(_directory, SaveFile.FileName)), Times.Once);
    files.VerifyNoOtherCalls();
  }
}