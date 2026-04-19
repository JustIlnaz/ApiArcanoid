using Microsoft.AspNetCore.Mvc;

namespace TestWebApi321.Interfaces
{
    public interface ICoinService
    {
        Task<IActionResult> GetBalanceAsync(int userId);
        Task<IActionResult> GetTransactionHistoryAsync(int userId, int limit = 50);
        Task<IActionResult> StartGameSessionAsync(int userId);
        Task<IActionResult> CompleteGameSessionAsync(int gameSessionId, int score, int levelReached, int coinsCollected);
    }
}
