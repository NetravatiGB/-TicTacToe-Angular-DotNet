using Microsoft.AspNetCore.Mvc;
using TicTacToe.Api.Models;
using TicTacToe.Api.Services;

namespace TicTacToe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly GameService _gameService;

    public GamesController(GameService gameService)
    {
        _gameService = gameService;
    }

    [HttpPost]
    public ActionResult<GameResponse> CreateGame([FromBody] CreateGameRequest request)
    {
        var game = _gameService.CreateGame(request.Mode);
        return Ok(_gameService.ToResponse(game));
    }

    [HttpGet("{id}")]
    public ActionResult<GameResponse> GetGame(Guid id)
    {
        var game = _gameService.GetGame(id);
        if (game == null) return NotFound("Game not found");
        return Ok(_gameService.ToResponse(game));
    }

    [HttpPost("{id}/moves")]
    public ActionResult<GameResponse> MakeMove(Guid id, [FromBody] MoveRequest request)
    {
        var (game, error) = _gameService.MakeMove(id, request);
        if (game == null) return NotFound(error);
        if (error != null) return BadRequest(new { error });
        return Ok(_gameService.ToResponse(game));
    }

    [HttpPost("{id}/undo")]
    public ActionResult<GameResponse> UndoMove(Guid id)
    {
        var (game, error) = _gameService.UndoMove(id);
        if (game == null) return NotFound(error);
        if (error != null) return BadRequest(new { error });
        return Ok(_gameService.ToResponse(game));
    }

    [HttpPost("{id}/reset")]
    public ActionResult<GameResponse> ResetGame(Guid id)
    {
        var game = _gameService.ResetGame(id);
        if (game == null) return NotFound("Game not found");
        return Ok(_gameService.ToResponse(game));
    }
}
