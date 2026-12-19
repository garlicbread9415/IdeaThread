# IdeaThread

IdeaThread is an offline whiteboard for turning short notes into connected diagrams. Click anywhere to type, then right-drag from one idea to the next. Click a free arrow endpoint to start another idea.

## Run on Windows

Download **IdeaThread.exe** from [Releases](../../releases/latest) and run it on 64-bit Windows with Microsoft Edge WebView2 Runtime and .NET Framework 4.7.2 or later. The executable is unsigned. No separate app installer is needed.

For the browser version, open index.html in a modern desktop browser.

## Controls

| Input | Action |
| --- | --- |
| Click / drag | Write, move or select |
| Right-drag or two right-clicks | Connect points |
| Scroll / middle-drag | Zoom / pan |
| Space / C / Q | Tool, colour and object wheels |
| Tab / Shift+Tab while typing | Create a connected idea to the right or left |
| Tab after shorthand expansion | Restore the abbreviation |
| Ctrl+F | Search |
| Alt+B | Open boards, files, saved views, history and settings |
| ? | Show controls |

Hold a wheel key to see the options, or flick before the wheel appears. Release Space for one use or start dragging while holding it to keep a tool active.

## Storage and backups

Boards are local to each browser profile. The Windows app stores its profile under %LOCALAPPDATA%\IdeaThread. Use **Files** to export an editable .IdeaThread backup including images, or export artwork as PNG, SVG or PDF. Importing opens a separate copy. Local history keeps up to 20 checkpoints per board.

## Build from source

On x64 Windows with Windows PowerShell, .NET Framework and the WebView2 Runtime installed, run these commands from the repository root.

    .\desktop\build.ps1
    Start-Process .\IdeaThread.exe -ArgumentList '--self-test' -Wait

The build script retrieves Microsoft.Web.WebView2 1.0.2903.40 from NuGet and verifies the signatures of the three SDK binaries. It embeds those binaries, the SDK license and notices, and index.html in IdeaThread.exe. Runtime files and notices are extracted under %LOCALAPPDATA%\IdeaThread\Runtime. The self-test uses a separate local profile and writes IdeaThread-test.log.
