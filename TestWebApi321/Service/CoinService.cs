using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestWebApi321.DatabaseContext;
using TestWebApi321.Interfaces;
using TestWebApi321.Models;

namespace TestWebApi321.Service
{
    public class CoinService : ICoinService
    {
        private readonly ContextDb _dbContext;

        public CoinService(ContextDb dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> GetBalanceAsync(int userId)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.id_User == userId);
                if (user == null)
                    return new NotFoundObjectResult(new { error = "Пользователь не найден" });

                return new OkObjectResult(new 
                { 
                    userId, 
                    coins = user.Coins, 
                    timestamp = DateTime.UtcNow,
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> GetTransactionHistoryAsync(int userId, int limit = 50)
        {
            try
            {
                if (limit < 1 || limit > 100)
                    limit = 50;

                var transactions = await _dbContext.Coins
                    .Where(c => c.id_User == userId)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(limit)
                    .ToListAsync();

                return new OkObjectResult(new 
                { 
                    userId, 
                    transactions, 
                    count = transactions.Count,
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> StartGameSessionAsync(int userId)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.id_User == userId);
                if (user == null)
                    return new NotFoundObjectResult(new { error = "Пользователь не найден" });

                var gameSession = new GameSession
                {
                    id_User = userId,
                    IsActive = true,
                    StartedAt = DateTime.UtcNow
                };

                await _dbContext.GameSessions.AddAsync(gameSession);
                await _dbContext.SaveChangesAsync();

                return new OkObjectResult(new 
                { 
                    gameSessionId = gameSession.id_GameSession,
                    userId,
                    startedAt = gameSession.StartedAt,
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> CompleteGameSessionAsync(int gameSessionId, int score, int levelReached, int coinsCollected)
        {
            try
            {
                if (score < 0 || levelReached < 1 || coinsCollected < 0)
                    return new BadRequestObjectResult(new { error = "Некорректные данные игры", status = false });

                var gameSession = await _dbContext.GameSessions.FirstOrDefaultAsync(g => g.id_GameSession == gameSessionId);
                if (gameSession == null)
                    return new NotFoundObjectResult(new { error = "Игровая сессия не найдена", status = false });

                long coinsEarned = coinsCollected;

                gameSession.Score = score;
                gameSession.LevelReached = levelReached;
                gameSession.CoinsEarned = coinsEarned;
                gameSession.IsActive = false;
                gameSession.EndedAt = DateTime.UtcNow;

                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.id_User == gameSession.id_User);
                if (user == null)
                    return new NotFoundObjectResult(new { error = "Пользователь не найден", status = false });

                user.Coins += coinsEarned;

                if (score > user.HighScore)
                {
                    user.HighScore = score;
                    user.LastPlayedAt = DateTime.UtcNow;
                }

                var transaction = new Coin
                {
                    id_User = gameSession.id_User,
                    Amount = coinsEarned,
                    TransactionType = "game_reward",
                    Description = $"Награда за игру. Собрано монет: {coinsCollected}, Уровень: {levelReached}, Очки: {score}",
                    BalanceAfter = user.Coins
                };

                await _dbContext.Coins.AddAsync(transaction);
                await _dbContext.SaveChangesAsync();

                return new OkObjectResult(new 
                { 
                    gameSessionId = gameSessionId,
                    coinsEarned,
                    totalCoins = user.Coins,
                    message = "Игра завершена успешно",
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<bool> AddCoinsInternalAsync(int userId, long amount, string transactionType, string description)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.id_User == userId);
                if (user == null)
                    return false;

                user.Coins += amount;

                var transaction = new Coin
                {
                    id_User = userId,
                    Amount = amount,
                    TransactionType = transactionType,
                    Description = description,
                    BalanceAfter = user.Coins
                };

                await _dbContext.Coins.AddAsync(transaction);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveCoinsInternalAsync(int userId, long amount, string description)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.id_User == userId);
                if (user == null || user.Coins < amount)
                    return false;

                user.Coins -= amount;

                var transaction = new Coin
                {
                    id_User = userId,
                    Amount = -amount,
                    TransactionType = "purchase",
                    Description = description,
                    BalanceAfter = user.Coins
                };

                await _dbContext.Coins.AddAsync(transaction);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<long> GetUserCoinsInternalAsync(int userId)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.id_User == userId);
            if (user == null)
                return 0;

            return user.Coins;
        }
    }
}

