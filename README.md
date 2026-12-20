# IdeaThread

IdeaThread is an offline whiteboard for brainstorming and writing. Capture thoughts on a canvas, connect related ideas, arrange them into an outline, and draft a document alongside the board.

## Download for Windows

1. Open the [latest IdeaThread release](https://github.com/garlicbread9415/IdeaThread/releases/latest).
2. Under **Assets**, download **IdeaThread.exe**. The public download requires no GitHub account.
3. Run the executable on 64-bit Windows. It requires Microsoft Edge WebView2 Runtime and .NET Framework 4.7.2 or later. IdeaThread is portable and the executable is unsigned.

For the browser edition, open [IdeaThread on the web](https://quickboard-ideas-7q4.colorfulmoose2.chatgpt.site/) if you have access, or download the source and open the included index.html in a modern desktop browser.

## Features

| Area | What you can do |
| --- | --- |
| Whiteboard | Brainstorm on an infinite canvas with cursor-centred zoom, panning, selection, undo, redo and autosave. A skippable startup tutorial can be replayed from Settings. |
| Text and connections | Click to create or edit borderless text. Long notes wrap automatically. Format text, branch to a connected idea with Tab, and click free arrow endpoints to start attached notes. Reattach, bend, reverse and label connections, with plain, dashed and double-ended styles. |
| Drawing and images | Draw with a pen or highlighter, erase marks, and draw rectangles or ellipses. Paste or drop images onto the board and resize them with a handle. |
| Gesture wheels | Use Space for tools, C for colours, and Q for object actions. Flick for immediate selection or hold to see the wheel. Tool choices support one-use and persistent modes. Customize directions, assignments, colours, activation keys and timing. Fixed menus provide clickable access. |
| Organization | Select with a rectangle or lasso, group, lock, duplicate, reorder and nudge objects. Align or tidy a selection and use snapping guides while moving ideas. |
| Writing Desk | Keep an outline and document alongside the canvas. Collect selected ideas, drag to reorder them, then append the ordered outline to the document. Each board has its own outline and draft. |
| Shorthand | Turn on optional text expansion and edit dictionaries, triggers and multiline templates. Press Tab immediately after an expansion to restore the abbreviation. Import and export dictionaries. |
| Board library | Create, rename, duplicate and search boards. File them into folders, archive and restore them, or back up and restore the entire library. |
| Navigation and history | Search note text and connection labels, use a minimap, save camera views and focus on selected content. Each board keeps up to 20 local checkpoints that can be restored as a copy. |
| Import and export | Import and export editable .quickboard files with images and writing content. Export PNG, SVG or PDF for the whole board, a selection or the visible area. Use .qblibrary files for library backups. |
| Settings | Customize keyboard shortcuts, the grid, canvas appearance, default text size, zoom sensitivity, snapping and export scale. Hide the interface while working. |

## Quick controls

| Input | Action |
| --- | --- |
| Left-click / left-drag | Write or edit / move or select |
| Right-drag or two right-clicks | Draw a connection |
| Scroll / middle-drag | Zoom / pan |
| Space / C / Q | Tool, colour and object wheels |
| Tab / Shift+Tab while typing | Branch right or left |
| Ctrl+F / M | Search / minimap |
| Alt+B | Open the board menu |
| ? | Show the full controls guide |

## Storage and backups

Desktop and browser data are stored locally in separate profiles. Upgrading the desktop executable keeps its profile at %LOCALAPPDATA%\Quickboard. Use **Alt+B → Files** to back up boards and transfer them between profiles or devices.

## Report a problem

Use **Send a beta report** on the [public project tracker](https://quickboard-progress-7q4.colorfulmoose2.chatgpt.site/). No account is needed. Include your app version, what you expected, and the steps to reproduce what happened.

## Build from source

On x64 Windows with Windows PowerShell and .NET Framework installed, run the build from the repository root.

    .\desktop\build.ps1

The script retrieves the Microsoft WebView2 SDK from NuGet, validates its binary signatures, and embeds the application and SDK notices. The local release build produces Quickboard.exe. GitHub Actions builds and publishes the same app as IdeaThread.exe when app or build files change on main.
