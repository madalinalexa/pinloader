# pinloader

pinloader allows you to download your pins and store a local copy.

pinloader is a local program that downloads your personal pin boards, and can display them on a local webpage.

pinloader takes as input a desired pin board as input from the user, along with accepting as input to the program the location of where this board should be downloaded.
   * The pins are then downloaded to the folder
   * The iamges are downloaded, alsong with relevant metadata such as pin description, links, titles e.t.c
   * All  sub-boards and sub-pins are also downloaded, and the folder structure/hierarchy of the selected board is maintained
   * This logic is to be implemented in c#

pinloader should have a react frontend. It should be simple, simply displaying the pin image, along with its title and description in a single local webpage on localhost.

## Prerequisites

- .NET 8 SDK
- Node.js 18+
- Pinterest Developer App credentials (register at https://developers.pinterest.com/apps/)

## Build

```powershell
dotnet build PinLoader.sln
cd src\pinloader-web && npm install && npm run build && cd ..\..
```

## Download Pins

```powershell
dotnet run --project src\PinLoader -- download --url "<BOARD_URL>" --output "<DIR>" --app-id "<ID>" --app-secret "<SECRET>"
```

Example:

```powershell
dotnet run --project src\PinLoader -- download --url "https://ie.pinterest.com/Neferpitoo/closet/" --output "./output" --app-id "YOUR_APP_ID" --app-secret "YOUR_APP_SECRET"
```

## View Pins Locally

```powershell
dotnet run --project src\PinLoader -- serve --data "<DIR>" --port 5000
# Open http://localhost:5000
```

## Run Tests

```powershell
dotnet test PinLoader.sln
```