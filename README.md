# Vidtuber – WPF port

A C# / WPF (.NET 8) port of [Vidtuber](https://github.com/jeanslack/Vidtuber),
the graphical front-end for **[yt-dlp](https://github.com/yt-dlp/yt-dlp)** written in
Python/wxPython by Gianluca Pernigotto (jeanslack).

This is an **unofficial, independent port** for Windows. It is not affiliated with
or endorsed by the original author. Please report problems with this port here,
not to the original project.

![Vidtuber WPF port – main window](Vidtuber.png)

## Features

- Add URLs by drag & drop, paste (Ctrl+V) or typing; metadata is fetched with yt-dlp
- Five download modes, as in the original: combined video, video by resolution,
  split audio/video, audio only, and format codes (with a format list loaded per URL)
- Playlist indexing (index / range), subtitle options, confirmation dialog
- yt-dlp options: output folder, file name options, metadata, thumbnails, network
  (proxy, timeouts, retries, external downloader), authentication, cookies,
  geo-restriction
- Colored download output with a progress bar
- Log files and a built-in log viewer (Ctrl+L)
- Exit / system shutdown after downloads finish, cache and log cleanup on exit
- Portable mode by default
- User interface in English, German and Hungarian

## Requirements

- Windows 10 or 11, x64
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) to run,
  .NET 8 SDK (or newer) to build
- External programs (not included):
  - `yt-dlp.exe` – <https://github.com/yt-dlp/yt-dlp/releases>
  - `ffmpeg.exe` and `ffprobe.exe` – <https://ffmpeg.org/download.html>

  Use a **static** ffmpeg build (for example the gyan.dev "release essentials" build).
  A "shared" build needs its DLLs next to `ffmpeg.exe`, otherwise post-processing fails.

## Build

```
build.cmd            Release build  -> src\Vidtuber\bin\Release\net8.0-windows\Vidtuber.exe
build.cmd debug      Debug build
build.cmd publish    Single-file build -> dist\Vidtuber.exe (needs the .NET 8 Desktop Runtime)
build.cmd clean      Delete bin, obj and dist
```

`Vidtuber.sln` can also be opened directly in Visual Studio 2022.

## Running

The executables are searched in this order:

1. the path set in Settings > Executables,
2. the `bin\` folder next to `Vidtuber.exe`,
3. `YT-DLP\bin\` and `FFMPEG\bin\` next to `Vidtuber.exe` (layout of the original Windows release),
4. the folder of `Vidtuber.exe`,
5. `PATH`.

### Portable mode

By default all data is stored in a `portable_data` folder next to the executable:

```
portable_data\settings.json
portable_data\log\
portable_data\cache\
portable_data\Media\Downloads\   (default download folder)
```

Paths inside the program folder are stored as relative paths, so the whole folder
can be moved. If the program folder is not writable (for example under
`Program Files`), `%APPDATA%\vidtuber` is used instead.

The settings file uses the same key names as the original Vidtuber.

### Command line

```
Vidtuber.exe --auto-exit     (or -ae) exit automatically when the downloads are finished
```

## Languages

The user interface is available in English, German and Hungarian. The language can be
chosen in Settings > General and takes effect after a restart. "System default" uses
the Windows display language if it is one of these, otherwise English.

All texts are in `src/Vidtuber/Core/Strings.cs`, one key per line with the three
translations. In XAML they are referenced with `{l:Tr key}`, in code with `Loc.T("key")`.
To add a language, add a column to every entry and register the language in `Core/Loc.cs`.

## Project structure

| C# file | Original Python module |
|---|---|
| `Core/AppSettings.cs` | `vt_sys/settings_manager.py` (same JSON keys) |
| `Core/AppPaths.cs` | `vt_sys/configurator.py` |
| `Core/LogFile.cs` | `vt_io/make_filelog.py` |
| `Core/CommandBuilder.cs` | `from_api_to_cli`, `drag_and_drop_command_build` |
| `Core/ProcessRunner.cs` | `vt_threads/downloader_thread.py`, `get_output_thread.py` |
| `Core/MediaInfo.cs` | `vt_io/io_tools.py` (`ytdlp_dump_single_json`, `dump_formats`) |
| `Core/SystemShutdown.cs` | `vt_threads/shutdown.py` |
| `Core/Util.cs` | `vt_utils/utils.py` (partly) |
| `Core/Loc.cs`, `Core/Strings.cs` | gettext catalogs (`locale/`) |
| `MainWindow.xaml` | `vt_main/main_frame.py` |
| `Views/UrlPanel` | `vt_panels/textdrop.py` |
| `Views/DownloaderPanel` | `vt_panels/downloader_gui.py`, `formatcode_id.py` |
| `Views/ProcessPanel` | `vt_panels/long_task_ytdlp.py` |
| `Views/ConfirmWindow` | `vt_dialogs/confirm_dialog.py` |
| `Views/PlaylistWindow` | `vt_dialogs/playlist_indexing.py` |
| `Views/SubtitlesWindow` | `vt_dialogs/subtitles_editor.py` |
| `Views/SettingsWindow` | `vt_dialogs/settings_vidtuber.py`, `settings_ytdlp.py` |
| `Views/LogsWindow` | `vt_dialogs/showlogs.py` |
| `Views/CountDownWindow` | `CountDownDlg` in `vt_dialogs/widget_utils.py` |

### Not ported (yet)

- first-run wizard (replaced by automatic detection of the executables)
- icon themes, toolbar position and size
- work notes, system information, links to the developer's other projects
- check for a new version
- the `--version`, `--check` and `--make-portable` command line options
- custom configuration, cache and log folders

### Differences from the original

- Windows only (WPF)
- extra menu item to update yt-dlp (`yt-dlp -U`)
- ffmpeg is checked at startup; a broken "shared" build (missing DLLs) is reported
- Windows "DLL not found" error dialogs of the child processes are suppressed

## License and credits

Vidtuber – Copyright © 2023-2026 Gianluca Pernigotto (jeanslack),
<https://github.com/jeanslack/Vidtuber>

This port is a modified version of Vidtuber: the program was rewritten in C# / WPF
in 2026. The application icon is taken from the original project.

This program is free software: you can redistribute it and/or modify it under the
terms of the GNU General Public License as published by the Free Software Foundation,
either version 3 of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful, but WITHOUT ANY
WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A
PARTICULAR PURPOSE. See the [GNU General Public License](LICENSE) for more details.

yt-dlp and FFmpeg are separate projects with their own licenses and are not part
of this repository.
