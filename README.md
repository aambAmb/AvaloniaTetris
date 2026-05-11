# Tetris on Avalonia

Cross-platform Tetris game built with Avalonia.

## Run

```powershell
dotnet restore --configfile NuGet.config
dotnet run --project src/Tetris.Desktop/Tetris.Desktop.csproj
```

## Projects

- `src/Tetris.Core`: game rules and state.
- `src/Tetris.UI`: shared Avalonia UI.
- `src/Tetris.Desktop`: Windows/Linux/macOS launcher.
- `src/Tetris.Browser`: WebAssembly launcher.
- `src/Tetris.Android`: Android launcher.
- `src/Tetris.iOS`: iOS launcher.

## Controls

- Left / Right: move
- Down: soft drop
- Up: rotate
- Space: hard drop
- P: pause
- R: restart
- On-screen buttons work on touch devices.
