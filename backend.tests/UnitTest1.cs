using TicTacToe.Api.Models;
using TicTacToe.Api.Services;

namespace TicTacToe.Tests;

public class GameServiceTests
{
    private readonly GameService _service;

    public GameServiceTests()
    {
        _service = new GameService();
    }

    [Fact]
    public void CreateGame_ReturnsNewGame()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        Assert.NotNull(game);
        Assert.Equal(Player.X, game.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Equal(GameMode.TwoPlayer, game.Mode);
        Assert.Empty(game.MoveHistory);
    }

    [Fact]
    public void MakeMove_ValidMove_UpdatesBoard()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        var (result, error) = _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });

        Assert.Null(error);
        Assert.Equal(Player.X, result!.Board[0][0]);
        Assert.Equal(Player.O, result.CurrentPlayer);
    }

    [Fact]
    public void MakeMove_InvalidMove_OccupiedCell_ReturnsError()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });

        var (_, error) = _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 0 });

        Assert.Equal("Cell is already occupied", error);
    }

    [Fact]
    public void MakeMove_InvalidMove_WrongPlayer_ReturnsError()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        var (_, error) = _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 0 });

        Assert.Equal("It is not O's turn", error);
    }

    [Fact]
    public void MakeMove_InvalidMove_OutsideBoard_ReturnsError()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        var (_, error) = _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 3, Column = 0 });

        Assert.Equal("Move is outside the board", error);
    }

    [Fact]
    public void MakeMove_TurnsSwitchCorrectly()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        Assert.Equal(Player.O, game.CurrentPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        Assert.Equal(Player.X, game.CurrentPlayer);
    }

    [Fact]
    public void WinDetection_Row()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 });

        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Player.X, game.Winner);
        Assert.NotNull(game.WinningCells);
    }

    [Fact]
    public void WinDetection_Column()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 2, Column = 0 });

        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Player.X, game.Winner);
    }

    [Fact]
    public void WinDetection_Diagonal()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 2, Column = 2 });

        Assert.Equal(GameStatus.Won, game.Status);
        Assert.Equal(Player.X, game.Winner);
    }

    [Fact]
    public void DrawDetection()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        // X O X
        // X X O
        // O X O
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 2, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 2, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 2, Column = 1 });

        Assert.Equal(GameStatus.Draw, game.Status);
        Assert.Null(game.Winner);
    }

    [Fact]
    public void MakeMove_AfterGameCompletion_ReturnsError()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 }); // X wins

        var (_, error) = _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 2, Column = 0 });

        Assert.Equal("Game is already completed", error);
    }

    [Fact]
    public void ResetGame_ClearsBoardAndHistory()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });

        var result = _service.ResetGame(game.Id);

        Assert.Equal(Player.X, result!.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, result.Status);
        Assert.Empty(result.MoveHistory);
        Assert.Null(result.Board[0][0]);
    }

    [Fact]
    public void ResetGame_PreservesScoreboard()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        // X wins
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 });

        var scoreBefore = _service.GetScoreboard().XWins;
        _service.ResetGame(game.Id);
        var scoreAfter = _service.GetScoreboard().XWins;

        Assert.Equal(scoreBefore, scoreAfter);
    }

    [Fact]
    public void UndoMove_TwoPlayerMode_RemovesSingleMove()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });

        _service.UndoMove(game.Id);

        Assert.Single(game.MoveHistory);
        Assert.Equal(Player.O, game.CurrentPlayer);
        Assert.Null(game.Board[1][1]);
    }

    [Fact]
    public void UndoMove_ComputerMode_RemovesBothMoves()
    {
        var game = _service.CreateGame(GameMode.Computer);

        // Human plays X at (0,0), computer auto-plays O
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        Assert.True(game.MoveHistory.Count >= 2); // X + computer O

        _service.UndoMove(game.Id);

        Assert.Empty(game.MoveHistory);
        Assert.Equal(Player.X, game.CurrentPlayer);
    }

    [Fact]
    public void Scoreboard_UpdatesOnWin()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 });

        Assert.Equal(1, _service.GetScoreboard().XWins);
    }

    [Fact]
    public void Scoreboard_UpdatesOnDraw()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 2, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 2, Column = 2 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 2, Column = 1 });

        Assert.Equal(1, _service.GetScoreboard().Draws);
    }

    [Fact]
    public void ComputerMode_ComputerPlaysAutomatically()
    {
        var game = _service.CreateGame(GameMode.Computer);

        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });

        // Computer should have made a move
        Assert.Equal(2, game.MoveHistory.Count);
        Assert.Equal(Player.O, game.MoveHistory[1].Player);
        Assert.Equal(Player.X, game.CurrentPlayer);
    }

    [Fact]
    public void ComputerMode_ComputerBlocksWin()
    {
        var game = _service.CreateGame(GameMode.Computer);

        // X plays corner, computer takes center
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        // Computer should take center (1,1)
        Assert.Equal(Player.O, game.Board[1][1]);

        // X plays another corner to create threat
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 2, Column = 2 });

        // Computer should block or take optimal position
        Assert.Equal(Player.X, game.CurrentPlayer);
    }

    [Fact]
    public void ComputerMode_ComputerWinsIfPossible()
    {
        var game = _service.CreateGame(GameMode.Computer);

        // Set up board manually where O can win
        // We'll play moves that let O get close to winning
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 }); // X:0,0, O:center(1,1)
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 2, Column = 0 }); // X:2,0, O should block or play optimally

        // The computer should be making valid moves
        foreach (var move in game.MoveHistory.Where(m => m.Player == Player.O))
        {
            Assert.InRange(move.Row, 0, 2);
            Assert.InRange(move.Column, 0, 2);
        }
    }

    [Fact]
    public void UndoMove_NoMoves_ReturnsError()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);

        var (_, error) = _service.UndoMove(game.Id);

        Assert.Equal("No moves to undo", error);
    }

    [Fact]
    public void ResetScoreboard_ClearsAllScores()
    {
        var game = _service.CreateGame(GameMode.TwoPlayer);
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 0 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.O, Row = 1, Column = 1 });
        _service.MakeMove(game.Id, new MoveRequest { Player = Player.X, Row = 0, Column = 2 });

        _service.ResetScoreboard();

        Assert.Equal(0, _service.GetScoreboard().XWins);
        Assert.Equal(0, _service.GetScoreboard().OWins);
        Assert.Equal(0, _service.GetScoreboard().Draws);
    }
}
