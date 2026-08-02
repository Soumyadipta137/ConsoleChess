# ♟ Console Chess

A terminal-based chess game developed in **C#** with a custom ANSI rendering system, object-oriented game architecture, and Unicode-based graphics.

The project was built to explore object-oriented design, game architecture, and terminal rendering without relying on external graphics libraries or game engines. The entire interface—including the board, animations, highlighting, timers, and captured pieces—is rendered directly inside the console using ANSI escape sequences.

---

## Preview

<table>
<tr>
<td align="center">
<b>Gameplay</b><br><br>
<img src="readmeImages/running.png" width="100%">
</td>

<td align="center">
<b>Winner Screen</b><br><br>
<img src="readmeImages/win.png" width="100%">
</td>
</tr>
</table>

---

# Features

### Gameplay

- Standard 8×8 chess board
- Turn-based gameplay
- Individual movement rules for all chess pieces
- Piece capturing
- Path obstruction validation
- Pawn first-move logic
- Material score tracking
- Player timers
- Win detection by king capture

### User Interface

- Unicode chess pieces
- ANSI true-color (24-bit RGB) rendering
- Animated borders and title
- Cursor-based board navigation
- Piece selection highlighting
- Captured piece display
- Winner screen

---

# Design

The project is divided into four primary components.

| Component | Responsibility |
|----------|----------------|
| **GameLoop** | Input handling, frame updates, timers and rendering |
| **ChessBoard** | Board state, move validation, captures and turn management |
| **Piece** | Piece hierarchy implementing movement behaviour through polymorphism |
| **ColourText** | Reusable ANSI rendering utility for terminal graphics |

This separation keeps rendering independent from gameplay logic and allows each component to focus on a single responsibility.

---

# Object-Oriented Piece System

Each chess piece inherits from a common `Piece` base class and overrides only the behaviour unique to that piece.

```csharp
virtual bool IsMovable(...)
virtual bool IsCapturable(...)
virtual List<Position> PathBoxes(...)
```

Movement rules remain encapsulated within the corresponding piece class instead of being implemented through large conditional blocks.

Sliding pieces (Queen, Bishop and Rook) additionally perform path validation to ensure intermediate squares are unoccupied before completing a move.

---

# ColourText Rendering Utility

The project includes a reusable rendering component named **ColourText**, developed independently from the chess logic.

It provides:

- ANSI RGB foreground and background colours
- Cursor positioning
- Animated colour interpolation
- Generic border generation
- Time-based colour animation
- Text alignment utilities

Although created for this project, the component is generic enough to be reused in other terminal-based applications.

---

# Technologies

- C#
- .NET
- ANSI Escape Sequences
- Unicode Chess Symbols

No third-party graphics libraries or game engines are used.

---

# Controls

| Key | Action |
|------|--------|
| **W** | Move cursor up |
| **A** | Move cursor left |
| **S** | Move cursor down |
| **D** | Move cursor right |
| **Space** | Select / Move piece |
| **Esc** | Exit |

---

# Running

Clone the repository and run using the .NET CLI.

```bash
dotnet run
```

To generate a standalone executable:

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

> **Note**
>
> Unicode chess symbols are rendered differently by different terminal applications and fonts. The project was primarily developed and tested in the **VS Code Integrated Terminal**, where the intended appearance is preserved.

---

# Current Limitations

The project currently focuses on implementing the core gameplay architecture rather than every official chess rule.

The following features are not yet implemented:

- Check detection
- Checkmate
- Castling
- En passant
- Pawn promotion
- Draw conditions
- AI opponent
- Multiplayer

---

# Future Improvements

Potential additions include:

- Complete FIDE rule enforcement
- Checkmate detection
- Minimax AI with Alpha-Beta pruning
- Move history
- Undo / Redo
- Save & Load support
- PGN export
- FEN import/export
- Board themes

---

# Repository Structure

```
ConsoleChess
│
├── Program.cs
├── Board.cs
├── Piece.cs
├── Text.cs
├── README.md
└── screenshots/
```

---

# Author

**Soumyadipta**

Built as a personal project to explore object-oriented programming, console rendering, and game architecture in C#.