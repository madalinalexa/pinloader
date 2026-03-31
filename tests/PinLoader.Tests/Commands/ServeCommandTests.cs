using PinLoader.Services;

namespace PinLoader.Tests.Commands;

public class ServeCommandTests : IDisposable
{
    private readonly string _tempDir;

    public ServeCommandTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "pinloader-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    [Fact]
    public async Task ReadBoardMetadata_ReturnsBoard()
    {
        var boardJson = """{"id":"b1","name":"Test Board","description":"desc","url":"/test/","pin_count":10,"created_at":"2024-01-01"}""";
        await File.WriteAllTextAsync(Path.Combine(_tempDir, "board.json"), boardJson);

        var board = await MetadataStore.ReadBoardMetadataAsync(_tempDir);

        Assert.NotNull(board);
        Assert.Equal("b1", board.Id);
        Assert.Equal("Test Board", board.Name);
    }

    [Fact]
    public async Task ReadAllPins_FindsPinsInSubfolders()
    {
        var pin1Dir = Path.Combine(_tempDir, "pins", "pin1");
        var pin2Dir = Path.Combine(_tempDir, "pins", "pin2");
        Directory.CreateDirectory(pin1Dir);
        Directory.CreateDirectory(pin2Dir);

        var pin1Json = """{"id":"pin1","title":"Pin 1","description":null,"link":null,"dominant_color":null,"created_at":null,"media":null}""";
        var pin2Json = """{"id":"pin2","title":"Pin 2","description":null,"link":null,"dominant_color":null,"created_at":null,"media":null}""";
        await File.WriteAllTextAsync(Path.Combine(pin1Dir, "metadata.json"), pin1Json);
        await File.WriteAllTextAsync(Path.Combine(pin2Dir, "metadata.json"), pin2Json);

        var pins = await MetadataStore.ReadAllPinsAsync(_tempDir);

        Assert.Equal(2, pins.Count);
    }

    [Fact]
    public async Task ReadAllSections_FindsSectionFolders()
    {
        var sectionADir = Path.Combine(_tempDir, "sections", "section-a");
        var sectionBDir = Path.Combine(_tempDir, "sections", "section-b");
        Directory.CreateDirectory(sectionADir);
        Directory.CreateDirectory(sectionBDir);

        var sectionAJson = """{"id":"s1","title":"Section A","pin_count":3}""";
        var sectionBJson = """{"id":"s2","title":"Section B","pin_count":5}""";
        await File.WriteAllTextAsync(Path.Combine(sectionADir, "section.json"), sectionAJson);
        await File.WriteAllTextAsync(Path.Combine(sectionBDir, "section.json"), sectionBJson);

        var sections = await MetadataStore.ReadAllSectionsAsync(_tempDir);

        Assert.Equal(2, sections.Count);
    }
}
