# BackgroundImageService

**English** | [Русский](README.ru.md)

![build](https://github.com/MaratMR/BackgroundImageService/actions/workflows/build.yml/badge.svg)

A Windows utility that downloads random wallpapers from [wallhaven.cc](https://wallhaven.cc) and sets them as your desktop background. It runs one shot: change a wallpaper, then exit. Change wallpapers from the desktop context menu or on a schedule via Task Scheduler.

## Requirements

- Windows 10/11
- .NET 10 (not needed with the self-contained publish, see [Build](#build))

## Quick start

1. Get a wallhaven API key: your wallhaven.cc profile → the **API** section → *API key*. Optional, but it raises request limits.
2. Create `appsettings.local.json` next to `BackgroundImageService.exe`:

```json
{
  "GeneratedImagesDir": "C:\\Wallpapers",
  "ClearOldImages": true,
  "WallHaven": {
    "Tag": "nature",
    "Sorting": "random",
    "Resolution": "2560x1440",
    "Categories": { "general": true, "anime": false, "people": false },
    "Purity": { "sfw": true, "sketchy": true, "nsfw": false },
    "ApiKey": "***"
  }
}
```

3. Run `BackgroundImageService.exe` — the wallpaper changes immediately. Logs go to the `logs` folder next to the exe.

Note: `appsettings.local.json` overrides `appsettings.json`, environment variables and command-line arguments. Keep your personal settings (paths, key) there — the file is in `.gitignore` and never lands in the repository.

## Desktop context menu

```powershell
BackgroundImageService.exe install-menu    # add "Next background image" to the right-click menu of the desktop
BackgroundImageService.exe uninstall-menu  # remove it
```

Entries go to `HKCU\Software\Classes\DesktopBackground\shell` — no administrator rights required. If you move the exe to another folder, run `install-menu` again (the path is stored in the registry).

## Schedule

There is no built-in scheduler — the app exits right after changing the wallpaper. For automatic changes create a task in **Task Scheduler**: a time trigger, action "Start a program" → path to `BackgroundImageService.exe`.

## Configuration

| Key | Default | Description |
|---|---|---|
| `GeneratedImagesDir` | `Wallpapers` | Where to store wallpapers |
| `ClearOldImages` | `true` | Before saving a new wallpaper, delete old `jpg`/`jpeg`/`png` files from `GeneratedImagesDir` (other files are never deleted; a drive-root path is refused) |
| `WallHaven:Tag` | *(empty)* | wallhaven search tag |
| `WallHaven:Sorting` | `random` | `random`, `date_add`, `top`, etc. — see the [wallhaven API](https://wallhaven.cc/help/api) |
| `WallHaven:Order` | `desc` | `asc` / `desc` |
| `WallHaven:TopRange` | `1M` | Period for `Sorting: top`: `1d`, `1w`, `1M`, `3M`, `6M`, `1y` |
| `WallHaven:Resolution` | *(empty)* | e.g. `2560x1440` |
| `WallHaven:Ratio` | `16x9` | e.g. `16x9` |
| `WallHaven:Categories` | `general=true` | `general` / `anime` / `people` flags |
| `WallHaven:Purity` | `sfw+sketchy` | `sfw` / `sketchy` / `nsfw` flags |
| `WallHaven:ApiKey` | *(empty)* | Sent as the `X-Api-Key` header |
| `WallHaven:RandomizeSeed` | `false` | A fresh random selection per request (otherwise wallhaven returns a cached set) |
| `Logging:File:Path` | `logs\log-.txt` | Log file (Serilog); a relative path is resolved against the exe folder |
| `Logging:File:RollingInterval` | `Day` | Log rotation interval |
| `Logging:File:RetainedFileCountLimit` | `14` | How many log files to keep |

## Build

```powershell
dotnet build BackgroundImageService.sln -c Release

# self-contained single-file exe:
dotnet publish BackgroundImageService/BackgroundImageService.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o C:\WallpaperService
```

## How it works

The app requests the first page of wallhaven search results for the configured filters, picks a random image, downloads it into `GeneratedImagesDir` and applies it via `SystemParametersInfo`. Registry writes happen only through `install-menu`/`uninstall-menu`.

## License

MIT — see [LICENSE](LICENSE).
