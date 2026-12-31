# WPF Tabbed Code Editor

A lightweight, dark-themed **WPF custom `TabControl` and tabbed Lua code editor UI template**, originally designed as a **Roblox executor UI frontend** using **C# (.NET Framework 4.7.2)** and **AvalonEdit**. It showcases a borderless rounded window shell, custom-templated tabs with inline close buttons, smooth XAML hover color animations, a scrollable tab strip with an inline `+` button, and per-tab Lua syntax highlighting.

> **UI-Only Template:** This repository contains only the WPF user interface, XAML animations, tab management, and AvalonEdit code editor — no injection, attachment, or execution backend is included.

---

## Features

- **Custom Animated WPF `TabControl`**:
  - Rounded tab headers (`CornerRadius="5,5,0,0"`) with smooth `ColorAnimation` transitions on hover (`#66DE3C6F`) and selection (`#99DE3C6F`).
  - Inline circular close (`x`) button on each tab that targets and removes the exact clicked `TabItem`.
  - Scrollable tab strip (`ScrollViewer`) paired with an inline `+` button to dynamically spawn new editor tabs.
  - Right-click tab context menu with inline **Rename** input and **Remove** tab actions.
  - Full `TabStripPlacement` template support (`Top`, `Bottom`, `Left`, `Right`).
- **AvalonEdit Code Editor Integration**:
  - Each tab hosts its own `ICSharpCode.AvalonEdit.TextEditor` instance (`Consolas` font, line numbers, custom margin divider).
  - Custom Lua syntax highlighting loaded from `Lua.xshd`.
  - Visual long-line truncation via `AvalonLines` (`VisualLineElementGenerator`, truncating rendered lines past 400 characters with `...`).
- **Borderless Dark Chrome & Animated Controls**:
  - Frameless rounded window (`AllowsTransparency="True"`, `WindowStyle="None"`) with click-and-drag movement.
  - Smooth hover animations (`ColorAnimation`) on toolbar actions and circular minimize/close buttons.
  - Local `./scripts` sidebar list with right-click **Load to Editor** and **Refresh**, plus **Open File**, **Save File**, and **Clear** actions.

---

## Project Structure

```text
WPF-Tabbed-Code-Editor/
├── WpfTabbedCodeEditor.sln
├── WpfTabbedCodeEditor/
│   ├── WpfTabbedCodeEditor.csproj         # .NET Framework 4.7.2 WPF project (PackageReference: AvalonEdit 6.0.1)
│   ├── App.xaml / App.xaml.cs    # Custom TabItem, CloseTabButton, and IconButton styles & animations
│   ├── MainWindow.xaml / .cs     # Borderless shell, custom TabControl template, editor & file actions
│   ├── AvalonLines.cs            # AvalonEdit VisualLineElementGenerator for long-line truncation
│   ├── Lua.xshd                  # Lua syntax highlighting definition (copied to output directory)
│   ├── App.config
│   └── Properties/               # Assembly metadata, resources, and settings
├── .gitignore
└── README.md
```

---

## Getting Started

### Prerequisites
- **Windows** with **Visual Studio 2019 / 2022** (`.NET desktop development` workload) and **.NET Framework 4.7.2 Developer Pack**

### Build & Run
1. Clone the repository:
   ```bash
   git clone https://github.com/Azels56/WPF-Tabbed-Code-Editor.git
   cd WPF-Tabbed-Code-Editor
   ```
2. Open `WpfTabbedCodeEditor.sln` in Visual Studio and press **F5** (NuGet automatically restores `AvalonEdit 6.0.1`), **or** build from the command line:
   ```powershell
   msbuild WpfTabbedCodeEditor.sln /t:Restore,Build /p:Configuration=Release
   ```
3. Run the compiled executable from `WpfTabbedCodeEditor\bin\Release\WpfTabbedCodeEditor.exe`.
