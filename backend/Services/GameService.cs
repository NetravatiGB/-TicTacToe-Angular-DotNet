using TicTacToe.Api.Models;

namespace TicTacToe.Api.Services;

public class GameService
{
    private readonly Dictionary<Guid, GameState> _games = new();
    private readonly Scoreboard _scoreboard = new();

    public GameState CreateGame(GameMode mode)
    {
        var game = new GameState
        {
            Id = Guid.NewGuid(),
            Mode = mode
        };
        _games[game.Id] = game;
        return game;
    }

    public GameState? GetGame(Guid id)
    {
        _games.TryGetValue(id, out var game);
        return game;
    }

    public (GameState? Game, string? Error) MakeMove(Guid id, MoveRequest request)
    {
        var game = GetGame(id);
        if (game == null) return (null, "Game not found");

        var error = ValidateMove(game, request);
        if (error != null) return (game, error);

        ApplyMove(game, request.Player, request.Row, request.Column);
        CheckGameEnd(game);

        if (game.Status == GameStatus.InProgress && game.Mode == GameMode.Computer && game.CurrentPlayer == Player.O)
        {
            var computerMove = GetComputerMove(game);
            if (computerMove != null)
            {
                ApplyMove(game, Player.O, computerMove.Value.Row, computerMove.Value.Col);
                CheckGameEnd(game);
            }
        }

        return (game, null);
    }

    public (GameState? Game, string? Error) UndoMove(Guid id)
    {
        var game = GetGame(id);
        if (game == null) return (null, "Game not found");
        if (game.MoveHistory.Count == 0) return (game, "No moves to undo");

        // Track if game was completed before undo for scoreboard adjustment
        var previousStatus = game.Status;
        var previousWinner = game.Winner;

        if (game.Mode == GameMode.Computer)
        {
            if (game.MoveHistory.Count >= 2 && game.MoveHistory[^1].Player == Player.O)
            {
                // Last move was computer's - remove both computer and human move
                RemoveLastMove(game);
                RemoveLastMove(game);
            }
            else
            {
                // Last move was human's (e.g., human won on their move)
                RemoveLastMove(game);
            }
        }
        else
        {
            RemoveLastMove(game);
        }

        // Adjust scoreboard if game was completed
        if (previousStatus == GameStatus.Won)
        {
            if (previousWinner == Player.X) _scoreboard.XWins--;
            else _scoreboard.OWins--;
        }
        else if (previousStatus == GameStatus.Draw)
        {
            _scoreboard.Draws--;
        }

        // Recalculate game status
        game.Status = GameStatus.InProgress;
        game.Winner = null;
        game.WinningCells = null;
        RecalculateGameStatus(game);

        return (game, null);
    }

    public GameState? ResetGame(Guid id)
    {
        var game = GetGame(id);
        if (game == null) return null;

        game.Board = new Player?[3][];
        for (int i = 0; i < 3; i++)
            game.Board[i] = new Player?[3];

        game.CurrentPlayer = Player.X;
        game.Status = GameStatus.InProgress;
        game.Winner = null;
        game.WinningCells = null;
        game.MoveHistory.Clear();

        return game;
    }

    public Scoreboard GetScoreboard() => _scoreboard;

    public void ResetScoreboard()
    {
        _scoreboard.XWins = 0;
        _scoreboard.OWins = 0;
        _scoreboard.Draws = 0;
    }

    private string? ValidateMove(GameState game, MoveRequest request)
    {
        if (game.Status != GameStatus.InProgress)
            return "Game is already completed";

        if (request.Row < 0 || request.Row > 2 || request.Column < 0 || request.Column > 2)
            return "Move is outside the board";

        if (game.Board[request.Row][request.Column] != null)
            return "Cell is already occupied";

        if (request.Player != game.CurrentPlayer)
            return $"It is not {request.Player}'s turn";

        return null;
    }

    private void ApplyMove(GameState game, Player player, int row, int col)
    {
        game.Board[row][col] = player;
        game.MoveHistory.Add(new Move
        {
            MoveNumber = game.MoveHistory.Count + 1,
            Player = player,
            Row = row,
            Column = col
        });
        game.CurrentPlayer = player == Player.X ? Player.O : Player.X;
    }

    private void RemoveLastMove(GameState game)
    {
        if (game.MoveHistory.Count == 0) return;
        var lastMove = game.MoveHistory[^1];
        game.Board[lastMove.Row][lastMove.Column] = null;
        game.MoveHistory.RemoveAt(game.MoveHistory.Count - 1);
        game.CurrentPlayer = lastMove.Player;
    }

    private void CheckGameEnd(GameState game)
    {
        var winResult = CheckWin(game.Board);
        if (winResult != null)
        {
            game.Status = GameStatus.Won;
            game.Winner = winResult.Value.Winner;
            game.WinningCells = winResult.Value.Cells;
            if (winResult.Value.Winner == Player.X) _scoreboard.XWins++;
            else _scoreboard.OWins++;
            return;
        }

        if (IsBoardFull(game.Board))
        {
            game.Status = GameStatus.Draw;
            _scoreboard.Draws++;
        }
    }

    private void RecalculateGameStatus(GameState game)
    {
        var winResult = CheckWin(game.Board);
        if (winResult != null)
        {
            game.Status = GameStatus.Won;
            game.Winner = winResult.Value.Winner;
            game.WinningCells = winResult.Value.Cells;
            if (winResult.Value.Winner == Player.X) _scoreboard.XWins++;
            else _scoreboard.OWins++;
            return;
        }

        if (IsBoardFull(game.Board))
        {
            game.Status = GameStatus.Draw;
            _scoreboard.Draws++;
        }
    }

    private bool IsBoardFull(Player?[][] board)
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (board[i][j] == null) return false;
        return true;
    }

    public (Player Winner, int[][] Cells)? CheckWin(Player?[][] board)
    {
        // Check rows
        for (int i = 0; i < 3; i++)
        {
            if (board[i][0] != null && board[i][0] == board[i][1] && board[i][1] == board[i][2])
                return (board[i][0]!.Value, new[] { new[] { i, 0 }, new[] { i, 1 }, new[] { i, 2 } });
        }

        // Check columns
        for (int j = 0; j < 3; j++)
        {
            if (board[0][j] != null && board[0][j] == board[1][j] && board[1][j] == board[2][j])
                return (board[0][j]!.Value, new[] { new[] { 0, j }, new[] { 1, j }, new[] { 2, j } });
        }

        // Check diagonals
        if (board[0][0] != null && board[0][0] == board[1][1] && board[1][1] == board[2][2])
            return (board[0][0]!.Value, new[] { new[] { 0, 0 }, new[] { 1, 1 }, new[] { 2, 2 } });

        if (board[0][2] != null && board[0][2] == board[1][1] && board[1][1] == board[2][0])
            return (board[0][2]!.Value, new[] { new[] { 0, 2 }, new[] { 1, 1 }, new[] { 2, 0 } });

        return null;
    }

    public (int Row, int Col)? GetComputerMove(GameState game)
    {
        // Priority 1: Win if possible
        var winMove = FindWinningMove(game.Board, Player.O);
        if (winMove != null) return winMove;

        // Priority 2: Block opponent
        var blockMove = FindWinningMove(game.Board, Player.X);
        if (blockMove != null) return blockMove;

        // Priority 3: Take center
        if (game.Board[1][1] == null) return (1, 1);

        // Priority 4: Take a corner
        int[][] corners = { new[] { 0, 0 }, new[] { 0, 2 }, new[] { 2, 0 }, new[] { 2, 2 } };
        foreach (var corner in corners)
        {
            if (game.Board[corner[0]][corner[1]] == null)
                return (corner[0], corner[1]);
        }

        // Priority 5: Take any available cell
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (game.Board[i][j] == null)
                    return (i, j);

        return null;
    }

    private (int Row, int Col)? FindWinningMove(Player?[][] board, Player player)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (board[i][j] == null)
                {
                    board[i][j] = player;
                    var win = CheckWin(board);
                    board[i][j] = null;
                    if (win != null && win.Value.Winner == player)
                        return (i, j);
                }
            }
        }
        return null;
    }

    public GameResponse ToResponse(GameState game)
    {
        return new GameResponse
        {
            Id = game.Id,
            Board = game.Board.Select(row => row.Select(cell => cell?.ToString()).ToArray()).ToArray(),
            CurrentPlayer = game.CurrentPlayer.ToString(),
            Mode = game.Mode == GameMode.TwoPlayer ? "TwoPlayer" : "Computer",
            Status = game.Status.ToString(),
            Winner = game.Winner?.ToString(),
            WinningCells = game.WinningCells,
            MoveHistory = game.MoveHistory.Select(m => new MoveResponse
            {
                MoveNumber = m.MoveNumber,
                Player = m.Player.ToString(),
                Position = $"Row {m.Row + 1}, Column {m.Column + 1}"
            }).ToList(),
            Scoreboard = _scoreboard
        };
    }
}
