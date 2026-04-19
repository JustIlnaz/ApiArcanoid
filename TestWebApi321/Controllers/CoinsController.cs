using Microsoft.AspNetCore.Mvc;
using TestWebApi321.Interfaces;

namespace TestWebApi321.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoinsController : ControllerBase
    {
        private readonly ICoinService _coinService;

        public CoinsController(ICoinService coinService)
        {
            _coinService = coinService;
        }

        [HttpGet("balance")]
        public async Task<IActionResult> GetBalance([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _coinService.GetBalanceAsync(userId);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetTransactionHistory([FromQuery] int userId, [FromQuery] int limit = 50)
        {
            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _coinService.GetTransactionHistoryAsync(userId, limit);
        }

        [HttpPost("game/start")]
        public async Task<IActionResult> StartGameSession([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _coinService.StartGameSessionAsync(userId);
        }

        [HttpPost("game/complete")]
        public async Task<IActionResult> CompleteGameSession([FromQuery] int userId, [FromBody] CompleteGameRequest request)
        {
            if (request == null)
                return BadRequest(new { error = "Некорректные данные", status = false });

            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _coinService.CompleteGameSessionAsync(request.GameSessionId, request.Score, request.LevelReached, request.CoinsCollected);
        }
    }

    public class CompleteGameRequest
    {
        public int GameSessionId { get; set; }
        public int Score { get; set; }
        public int LevelReached { get; set; }
        public int CoinsCollected { get; set; }
    }
}

