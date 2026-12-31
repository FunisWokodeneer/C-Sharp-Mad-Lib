# C# Mad Libs

C# Mad Libs is a small word-game project built while learning C#. Enter words in response to prompts, then see them used in a silly story.

## Download and play

**[Download the Windows console version](https://github.com/FunisWokodeneer/C-Sharp-Game-Central/releases/download/console-app-3/GameCentral-MadLibs-win-x64.zip)**

The downloadable Windows x64 build is published through the **C# Game Central** releases repository.

1. Download the ZIP from the link above.
2. Extract the ZIP.
3. Open the extracted folder in Windows Terminal or Command Prompt.
4. Run `MadLib.exe`.

This release is self-contained; a separate .NET installation is not required.

[View all C# Game Central releases](https://github.com/FunisWokodeneer/C-Sharp-Game-Central/releases).

## What's included

- **Console edition:** the original C# console project, with three playable Mad Lib stories.
- **Browser edition:** a Blazor WebAssembly project in `MadLibs.Blazor/`. Its recipe Mad Lib is at the `/madlibs` route.
- **Learning notes:** explanations of C# concepts and fixes made while building the project.

The `madlib4.cs` file is currently an empty starter stub and is not a playable story.

## Run the source code

### Console edition

Requirements: the .NET 10 SDK.

From the repository root:

```sh
cd C-Sharp-Mad-Lib
dotnet run
```

### Browser edition

Requirements: the .NET 10 SDK.

From the repository root:

```sh
dotnet run --project MadLibs.Blazor/MadLibs.Blazor.csproj
```

The development server prints the local address to open in your browser.

## Project structure

- `C-Sharp-Mad-Lib/` — console app source, learning notes, and AI-assistance disclosure.
- `MadLibs.Blazor/` — Blazor WebAssembly browser edition and its GitHub Pages deployment workflow.
- `madlib4.cs` — unfinished starter file.

## AI assistance

AI tools assisted with parts of this project. The original console project was written by the repository owner with GitHub Copilot assistance. The browser implementation and deployment workflow were generated with ChatGPT assistance. See [AI-ASSISTANCE.md](C-Sharp-Mad-Lib/AI-ASSISTANCE.md) for the detailed contribution record.

## Screenshot

A screenshot of the game should be added here before final Voyage submission. Capture the actual running game (not the repository or checklist), save it in the repository (for example, `docs/screenshot.png`), and link it here.

---

Made by Joshua Yang.
