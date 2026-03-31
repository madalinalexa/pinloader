using System.CommandLine;
using PinLoader.Commands;

var rootCommand = new RootCommand("PinLoader — Pinterest Board Downloader");
rootCommand.AddCommand(DownloadCommand.Create());
rootCommand.AddCommand(ServeCommand.Create());
return await rootCommand.InvokeAsync(args);
