namespace TicTacToe.Api.Models;

public enum Player
{
    X,
    O
}

public enum GameMode
{
    TwoPlayer,
    Computer
}

public enum GameStatus
{
    InProgress,
    Won,
    Draw
}

public class Move
{
    public int MoveNumber { get; set; }
    public Player Player { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
}

public class GameState
{
    public Guid Id { get; set; }
    public Player?[][] Board { get; set; } = new Player?[3][];
    public Player CurrentPlayer { get; set; } = Player.X;
    public GameMode Mode { get; set; }
    public GameStatus Status { get; set; } = GameStatus.InProgress;
    public Player? Winner { get; set; }
    public int[][]? WinningCells { get; set; }
    public List<Move> MoveHistory { get; set; } = new();

    public GameState()
    {
        for (int i = 0; i < 3; i++)
            Board[i] = new Player?[3];
    }
}

public class Scoreboard
{
    public int XWins { get; set; }
    public int OWins { get; set; }
    public int Draws { get; set; }
}

public class CreateGameRequest
{
    public GameMode Mode { get; set; }
}

public class MoveRequest
{
    public Player Player { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
}

public class GameResponse
{
    public Guid Id { get; set; }
    public string?[][] Board { get; set; } = null!;
    public string CurrentPlayer { get; set; } = null!;
    public string Mode { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string? Winner { get; set; }
    public int[][]? WinningCells { get; set; }
    public List<MoveResponse> MoveHistory { get; set; } = new();
    public Scoreboard Scoreboard { get; set; } = null!;
}

public class MoveResponse
{
    public int MoveNumber { get; set; }
    public string Player { get; set; } = null!;
    public string Position { get; set; } = null!;
}
