using System.Text.Json;
using PinLoader.Models;

namespace PinLoader.Services;

public static class MetadataStore
{
    private static readonly JsonSerializerOptions s_writeOptions = new() { WriteIndented = true };

    public static async Task WritePinMetadataAsync(Pin pin, string pinDir)
    {
        Directory.CreateDirectory(pinDir);
        var path = Path.Combine(pinDir, "metadata.json");
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, pin, s_writeOptions);
    }

    public static async Task WriteBoardMetadataAsync(Board board, string boardDir)
    {
        Directory.CreateDirectory(boardDir);
        var path = Path.Combine(boardDir, "board.json");
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, board, s_writeOptions);
    }

    public static async Task WriteSectionMetadataAsync(BoardSection section, string sectionDir)
    {
        Directory.CreateDirectory(sectionDir);
        var path = Path.Combine(sectionDir, "section.json");
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, section, s_writeOptions);
    }

    public static async Task<Board?> ReadBoardMetadataAsync(string boardDir)
    {
        var path = Path.Combine(boardDir, "board.json");
        if (!File.Exists(path))
            return null;

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<Board>(stream);
    }

    public static async Task<List<Pin>> ReadAllPinsAsync(string boardDir)
    {
        var pins = new List<Pin>();
        if (!Directory.Exists(boardDir))
            return pins;

        foreach (var file in Directory.EnumerateFiles(boardDir, "metadata.json", SearchOption.AllDirectories))
        {
            await using var stream = File.OpenRead(file);
            var pin = await JsonSerializer.DeserializeAsync<Pin>(stream);
            if (pin is not null)
                pins.Add(pin);
        }

        return pins;
    }

    public static async Task<List<BoardSection>> ReadAllSectionsAsync(string boardDir)
    {
        var sections = new List<BoardSection>();
        var sectionsDir = Path.Combine(boardDir, "sections");
        if (!Directory.Exists(sectionsDir))
            return sections;

        foreach (var dir in Directory.EnumerateDirectories(sectionsDir))
        {
            var file = Path.Combine(dir, "section.json");
            if (!File.Exists(file))
                continue;

            await using var stream = File.OpenRead(file);
            var section = await JsonSerializer.DeserializeAsync<BoardSection>(stream);
            if (section is not null)
                sections.Add(section);
        }

        return sections;
    }

    public static async Task<List<Pin>> ReadSectionPinsAsync(string boardDir, string sectionSlug)
    {
        var pins = new List<Pin>();
        var pinsDir = Path.Combine(boardDir, "sections", sectionSlug, "pins");
        if (!Directory.Exists(pinsDir))
            return pins;

        foreach (var dir in Directory.EnumerateDirectories(pinsDir))
        {
            var file = Path.Combine(dir, "metadata.json");
            if (!File.Exists(file))
                continue;

            await using var stream = File.OpenRead(file);
            var pin = await JsonSerializer.DeserializeAsync<Pin>(stream);
            if (pin is not null)
                pins.Add(pin);
        }

        return pins;
    }
}
