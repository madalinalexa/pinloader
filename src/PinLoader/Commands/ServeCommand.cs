using System.CommandLine;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using PinLoader.Models;
using PinLoader.Services;

namespace PinLoader.Commands;

public static class ServeCommand
{
    public static Command Create()
    {
        var dataOption = new Option<string>("--data", "Path to downloaded board data") { IsRequired = true };
        var portOption = new Option<int>("--port", () => 5000, "Port to serve on");

        var command = new Command("serve", "Serve downloaded pins on a local web page");
        command.AddOption(dataOption);
        command.AddOption(portOption);

        command.SetHandler(async (string dataPath, int port) =>
        {
            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseUrls($"http://localhost:{port}");
            var app = builder.Build();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.GetFullPath(dataPath)),
                RequestPath = "/images"
            });

            app.UseStaticFiles(); // serves from wwwroot

            app.MapGet("/api/board", async () =>
            {
                var board = await MetadataStore.ReadBoardMetadataAsync(dataPath);
                return board is not null ? Results.Ok(board) : Results.NotFound();
            });

            app.MapGet("/api/pins", async () =>
            {
                var pins = await MetadataStore.ReadAllPinsAsync(dataPath);
                return Results.Ok(pins);
            });

            app.MapGet("/api/sections", async () =>
            {
                var sections = await MetadataStore.ReadAllSectionsAsync(dataPath);
                return Results.Ok(sections);
            });

            app.MapGet("/api/sections/{slug}/pins", async (string slug) =>
            {
                var pins = await MetadataStore.ReadSectionPinsAsync(dataPath, slug);
                return Results.Ok(pins);
            });

            app.MapFallbackToFile("index.html"); // SPA fallback

            Console.WriteLine($"Serving pins from {Path.GetFullPath(dataPath)} on http://localhost:{port}");
            await app.RunAsync();
        }, dataOption, portOption);

        return command;
    }
}
