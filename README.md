# ♟ Console Chess

A terminal-based chess game written in **C#** featuring a fully custom ANSI-rendered user interface, animated console graphics, object-oriented chess piece architecture, move validation, timers, scoring, and capture tracking.

Unlike typical console applications, the project focuses on creating a polished game-like experience entirely inside the terminal without using any external graphics library.

---

## Features

### User Interface

- Unicode chess piece rendering
- ANSI true-color (24-bit RGB) console graphics
- Animated chromatic borders
- Animated title
- Keyboard controlled cursor
- Piece selection highlighting
- Player timers
- Material score display
- Captured piece display
- Winner screen
- Responsive redraw system

### Chess Gameplay

Implemented:

- Standard 8×8 chess board
- White and Black turns
- Piece movement
- Piece capturing
- Path obstruction detection
- Pawn first move
- Material scoring
- Win detection by king capture

Supported Pieces

- Pawn
- Knight
- Bishop
- Rook
- Queen
- King

---

## Project Structure

```
Manager
│
├── GameLoop
│   ├── Input
│   ├── Rendering
│   ├── Timers
│   └── UI Updates
│
├── ChessBoard
│   ├── Board State
│   ├── Movement
│   ├── Captures
│   ├── Turn Management
│   └── Score Calculation
│
├── Piece
│   ├── Pawn
│   ├── Knight
│   ├── Bishop
│   ├── Rook
│   ├── Queen
│   └── King
│
└── ColourText
    ├── ANSI Rendering
    ├── Animated Borders
    ├── Gradient Animation
    └── Box Drawing
```

---

## Design Highlights

### Object-Oriented Piece System

Every chess piece inherits from a common `Piece` base class.

Each piece overrides its own movement behaviour through polymorphism.

```csharp
virtual bool IsMovable(...)
virtual bool IsCapturable(...)
virtual List<Position> PathBoxes(...)
```

This keeps movement logic encapsulated inside the corresponding piece class.

---

### Custom Console Rendering Engine

The project includes a reusable ANSI rendering utility capable of

- RGB foreground/background colours
- Animated colour interpolation
- Text positioning
- Rectangle border generation
- Time-based colour animation

No external graphics library is used.

---

### Board Representation

The chess board is represented using

```csharp
Piece[,] board
```

with the coordinate convention

```
board[x, y]
```

where

```
(0,0)
```

represents the top-left square.

---

### Movement Validation

Move validation is separated into two stages:

1. Piece-specific movement rules
2. Path obstruction checking

This allows reusable movement logic across all sliding pieces.

---

## Technologies Used

- C#
- .NET
- ANSI Escape Sequences
- Unicode Chess Symbols

No third-party libraries were used.

---

## Controls

| Key | Action |
|------|--------|
| W | Move Cursor Up |
| A | Move Cursor Left |
| S | Move Cursor Down |
| D | Move Cursor Right |
| Space | Select / Move Piece |
| Esc | Exit |

---

## Current Limitations

The project currently does **not** implement

- Check detection
- Checkmate rules
- Castling
- En passant
- Pawn promotion
- Draw conditions
- Chess AI
- Multiplayer networking

The project currently ends when a king is captured.

---

## What I Learned

This project was primarily built as a learning exercise in C# and object-oriented programming.

Topics explored include

- Object-oriented design
- Inheritance
- Polymorphism
- Virtual methods
- Generic collections
- Lambda expressions
- Pattern matching
- Switch expressions
- Console rendering
- ANSI escape sequences
- Game loops
- Stopwatch timing
- Keyboard input handling
- Basic game architecture

---

## Future Improvements

Possible future additions include

- Complete chess rule enforcement
- Checkmate detection
- Move history
- Save/Load game
- PGN export
- AI opponent
- Minimax with Alpha-Beta pruning
- FEN import/export
- Board customization
- Undo/Redo support

---

## Screenshots

*(Add screenshots here)*

---

## Author

**Soumyadipta**

Built as a personal project to explore console rendering, game architecture, and object-oriented programming in C#.