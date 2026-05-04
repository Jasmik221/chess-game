# ♟️ Chess Game in C#

## 📌 Overview
Chess Game is a desktop chess application built in C# using WPF.  
The project implements chess rules, move validation, game ending conditions, and separates core game logic from the user interface.

---

## 🚀 Features

- Full chess rules implementation:
  - Piece movement
  - Castling
  - En passant
  - Pawn promotion
- Game end detection:
  - Checkmate
  - Stalemate
  - Insufficient material
  - Fifty-move rule
  - Threefold repetition
- Turn-based gameplay
- Graphical user interface built with WPF

---

## 🧠 Architecture

The project is divided into three main parts:

- **ChessLogic** – core game logic, board representation, pieces, moves and rules
- **ChessUI** – WPF user interface and player interaction
- **ChessLogic.Tests** – unit tests for the core game logic

---

## 🧩 UML Diagrams

### Class Diagram
![Class Diagram](docs/uml/chess_class_diagram.puml.png)

### Move Execution Flow
![Sequence Diagram](docs/uml/chess_move_sequence.puml.png)

### Move Execution Flow
## 📷 Screenshots

### Pawn Promotion
![Promotion](docs/screenshots/promotion.png)

### Stalemate
![Stalemate](docs/screenshots/stalemate.png)

### Draw by Insufficient Material
![Draw](docs/screenshots/Draw_Material.png)

### Checkmate
![Win](docs/screenshots/win.png)

---

## 🧪 Tests

The project includes unit tests written with xUnit.

Tested areas:
- board initialization
- board copying
- game state transitions
- legal move generation
- basic move validation

---

## 📷 Screenshots

The application supports advanced chess scenarios such as pawn promotion and different game endings.

![Chess Game](docs/screenshots/game.png)

---

## 🛠️ Technologies

- C#
- .NET
- WPF
- xUnit
- PlantUML
- Object-Oriented Programming

---

## ▶️ How to run

1. Clone the repository:

```bash
git clone https://github.com/Jasmik221/Szachy.git
```

2. Open the solution file in Visual Studio.

3. Set `ChessUI` as the startup project.

4. Run the application.

---

## 📈 Future Improvements

- AI opponent using Minimax
- Move history
- Undo move
- Online multiplayer
- More unit tests for special moves
