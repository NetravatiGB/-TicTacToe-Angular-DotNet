# Tic Tac Toe Application

A browser-based Tic Tac Toe game with Angular frontend and .NET Web API backend.

## Tech Stack

- **Frontend**: Angular 16 + TypeScript
- **Backend**: .NET 9 Web API (C#)
- **API Style**: REST API
- **Storage**: In-memory (singleton service)
- **Testing**: xUnit (backend), Karma/Jasmine (frontend)

## Features Implemented

- Standard 3x3 Tic Tac Toe game board
- Two Player Mode (X vs O)
- Play Against Computer mode with AI priority logic:
  1. Win if possible
  2. Block opponent's winning move
  3. Take center
  4. Take a corner
  5. Take any available cell
- Win detection (rows, columns, diagonals) with highlighted winning cells
- Draw detection
- Move history tracking (move number, player, position)
- Undo Last Move (mode-aware behavior)
- Session scoreboard (X wins, O wins, Draws)
- Reset Game (preserves scoreboard)
- Reset Scoreboard
- Backend as source of truth for all game state

## How to Run the Backend

```bash
cd backend
dotnet run
```

The API will be available at `http://localhost:5000`.

## How to Run the Frontend

```bash
cd frontend
npm install
ng serve
```

The application will be available at `http://localhost:4200`.

## API Endpoint Summary

| Method | Endpoint                  | Purpose                  |
|--------|---------------------------|--------------------------|
| POST   | /api/games                | Create a new game        |
| GET    | /api/games/{id}           | Get current game state   |
| POST   | /api/games/{id}/moves     | Submit a player move     |
| POST   | /api/games/{id}/undo      | Undo last move           |
| POST   | /api/games/{id}/reset     | Reset the current game   |
| GET    | /api/scoreboard           | Get scoreboard           |
| POST   | /api/scoreboard/reset     | Reset scoreboard         |

### Game State Response

```json
{
  "id": "guid",
  "board": [["X", null, "O"], [null, "X", null], [null, null, null]],
  "currentPlayer": "X",
  "mode": "TwoPlayer",
  "status": "InProgress",
  "winner": null,
  "winningCells": null,
  "moveHistory": [
    { "moveNumber": 1, "player": "X", "position": "Row 1, Column 1" }
  ],
  "scoreboard": { "xWins": 0, "oWins": 0, "draws": 0 }
}
```

### Move Request

```json
{
  "player": 0,
  "row": 0,
  "column": 0
}
```

Player values: 0 = X, 1 = O

## How to Run Tests

### Backend Tests

```bash
cd backend.tests
dotnet test
```

Covers: valid/invalid moves, turn switching, row/column/diagonal wins, draw detection, reset game, undo in both modes, scoreboard updates, computer move logic, and move after completion.

### Frontend Tests

```bash
cd frontend
ng test
```

## Design Decisions

1. **Undo Behavior (Option B)**: Undo is allowed after game completion. If a completed result is reversed through undo, the scoreboard is adjusted correctly.

2. **Backend State Ownership**: The backend is the single source of truth. The frontend renders whatever state the backend returns.

3. **Computer Mode Undo**: In computer mode, undo removes both the computer's last move AND the human's previous move as a pair, returning control to the human player.

4. **In-Memory Storage**: Used a singleton `GameService` for simplicity. Game state is lost when the server restarts.

5. **Scoreboard in Game Response**: The scoreboard is included in every game state response to reduce extra API calls.

## AI Tools and Prompt Summary

- **Tool Used**: Claude Code (AI-assisted development)
- **Approach**: Provided the full problem statement and asked for implementation following the specified tech stack
- **AI Generated**: Project scaffolding, game logic, API controllers, Angular components, styling, unit tests
- **Manual Review**: Verified game logic correctness, undo behavior per mode, computer AI priority, scoreboard consistency

## Known Limitations

- In-memory storage only (no persistence across server restarts)
- No authentication or multi-user session isolation
- Angular CLI version 16 (not the latest)
- No WebSocket for real-time updates (polling-based)

## Future Improvements

- Add persistent storage (SQLite)
- Add animations for moves and transitions
- Add sound effects
- Add game replay functionality
- Add difficulty levels for computer opponent (minimax algorithm)
- Add online multiplayer support
- Add player name customization
