# Chess Game in C#

A desktop chess application built with C# and WPF. The project keeps the chess
rules independent from the user interface and includes automated tests for the
most important rules and game-state transitions.

## Features

- Complete piece movement and legal-move validation
- Check, checkmate, and stalemate detection
- Castling on both sides
- En passant
- Promotion to queen, rook, bishop, or knight
- Draw detection:
  - insufficient material
  - fifty-move rule
  - threefold repetition
- Restart and pause menus
- WPF graphical interface

## Architecture

- **ChessLogic** — board representation, pieces, moves, validation, and results
- **ChessUI** — WPF interface and player interaction
- **ChessLogic.Tests** — xUnit regression and rules tests

The UI can only execute moves generated and validated by `ChessLogic`. This
keeps the game state valid even if another client uses the logic library later.

## Documentation

### Class diagram

![Class diagram](docs/uml/chess_class_diagram.puml.png)

### Move execution flow

![Move execution sequence](docs/uml/chess_move_sequence.puml.png)

## Screenshots

### Pawn promotion

![Promotion](docs/screenshots/promotion.png)

### Stalemate

![Stalemate](docs/screenshots/stalemate.png)

### Draw by insufficient material

![Draw](docs/screenshots/Draw_Material.png)

### Checkmate

![Win](docs/screenshots/win.png)

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio with the **.NET desktop development** workload, or the .NET CLI

## Run the application

```bash
git clone https://github.com/Jasmik221/chess-game.git
cd chess-game
dotnet run --project ChessUI/Ui.csproj
```

You can also open `Szachy.slnx` in Visual Studio and set `ChessUI` as the startup
project.

## Run the tests

```bash
dotnet test Szachy.slnx
```

The test suite covers board initialization and copying, move integrity,
castling, en passant, promotion, checkmate, threefold repetition, and
insufficient-material scenarios.

## Possible next steps

- AI opponent using minimax
- Move history and undo
- Online multiplayer
- Additional endgame and UI automation tests
