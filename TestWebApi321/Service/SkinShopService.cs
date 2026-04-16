using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestWebApi321.DatabaseContext;
using TestWebApi321.Interfaces;
using TestWebApi321.Models;

namespace TestWebApi321.Service
{
    public class SkinShopService : ISkinShopService
    {
        private readonly ContextDb _dbContext;
        private readonly CoinService _coinService;

        public SkinShopService(ContextDb dbContext, CoinService coinService)
        {
            _dbContext = dbContext;
            _coinService = coinService;
        }

        public async Task<IActionResult> GetAvailableSkinsAsync()
        {
            try
            {
                var skins = await _dbContext.Skins
                    .Where(s => s.IsAvailable)
                    .OrderBy(s => s.Price)
                    .ToListAsync();

                return new OkObjectResult(new 
                { 
                    count = skins.Count,
                    skins = skins.Select(s => new
                    {
                        id = s.id_Skin,
                        name = s.Name,
                        description = s.Description,
                        price = s.Price,
                        imageUrl = s.ImageUrl,
                        rarityLevel = s.RarityLevel,
                        rarity = GetRarityName(s.RarityLevel)
                    }),
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> GetUserSkinsAsync(int userId)
        {
            try
            {
                var userSkins = await _dbContext.UserSkins
                    .Where(us => us.id_User == userId)
                    .Include(us => us.Skin)
                    .ToListAsync();

                var equippedSkin = await _dbContext.UserSkins
                    .Where(us => us.id_User == userId && us.IsEquipped)
                    .FirstOrDefaultAsync();

                return new OkObjectResult(new 
                { 
                    userId,
                    count = userSkins.Count,
                    equippedSkinId = equippedSkin?.id_UserSkin,
                    skins = userSkins.Select(us => new
                    {
                        userSkinId = us.id_UserSkin,
                        skinId = us.id_Skin,
                        name = us.Skin.Name,
                        description = us.Skin.Description,
                        imageUrl = us.Skin.ImageUrl,
                        rarityLevel = us.Skin.RarityLevel,
                        rarity = GetRarityName(us.Skin.RarityLevel),
                        isEquipped = us.IsEquipped,
                        purchasedAt = us.PurchasedAt
                    }),
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> PurchaseSkinAsync(int userId, int skinId)
        {
            try
            {
                var skin = await _dbContext.Skins.FirstOrDefaultAsync(s => s.id_Skin == skinId);
                if (skin == null)
                    return new NotFoundObjectResult(new { error = "Скин не найден", status = false });

                if (!skin.IsAvailable)
                    return new BadRequestObjectResult(new { error = "Скин не доступен", status = false });

                var alreadyOwns = await _dbContext.UserSkins
                    .AnyAsync(us => us.id_User == userId && us.id_Skin == skinId);
                if (alreadyOwns)
                    return new BadRequestObjectResult(new { error = "Вы уже владеете этим скином", status = false });

                var userCoins = await _coinService.GetUserCoinsInternalAsync(userId);
                if (userCoins < skin.Price)
                    return new BadRequestObjectResult(new 
                    { 
                        error = "Недостаточно монет",
                        required = skin.Price,
                        available = userCoins,
                        status = false
                    });

                var coinRemoved = await _coinService.RemoveCoinsInternalAsync(userId, skin.Price, 
                    $"Покупка скина: {skin.Name}");
                if (!coinRemoved)
                    return new BadRequestObjectResult(new { error = "Не удалось совершить покупку", status = false });

                var userSkin = new UserSkin
                {
                    id_User = userId,
                    id_Skin = skinId,
                    PurchasedAt = DateTime.UtcNow
                };

                await _dbContext.UserSkins.AddAsync(userSkin);
                await _dbContext.SaveChangesAsync();

                var remainingCoins = await _coinService.GetUserCoinsInternalAsync(userId);

                return new OkObjectResult(new 
                { 
                    message = "Скин успешно куплен",
                    skinName = skin.Name,
                    pricePaid = skin.Price,
                    remainingCoins = remainingCoins,
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> EquipSkinAsync(int userId, int userSkinId)
        {
            try
            {
                var userSkin = await _dbContext.UserSkins
                    .FirstOrDefaultAsync(us => us.id_UserSkin == userSkinId && us.id_User == userId);

                if (userSkin == null)
                    return new NotFoundObjectResult(new { error = "Скин пользователя не найден", status = false });

                var equippedSkin = await _dbContext.UserSkins
                    .Where(us => us.id_User == userId && us.IsEquipped)
                    .FirstOrDefaultAsync();

                if (equippedSkin != null && equippedSkin.id_UserSkin != userSkinId)
                {
                    equippedSkin.IsEquipped = false;
                }

                userSkin.IsEquipped = true;

                await _dbContext.SaveChangesAsync();

                return new OkObjectResult(new 
                { 
                    message = "Скин успешно экипирован",
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        public async Task<IActionResult> UnequipSkinAsync(int userId)
        {
            try
            {
                var equippedSkin = await _dbContext.UserSkins
                    .Where(us => us.id_User == userId && us.IsEquipped)
                    .FirstOrDefaultAsync();

                if (equippedSkin == null)
                    return new NotFoundObjectResult(new { error = "Экипированный скин не найден", status = false });

                equippedSkin.IsEquipped = false;
                await _dbContext.SaveChangesAsync();

                return new OkObjectResult(new 
                { 
                    message = "Скин успешно снят",
                    status = true
                });
            }
            catch
            {
                return new StatusCodeResult(500);
            }
        }

        private string GetRarityName(int rarityLevel)
        {
            return rarityLevel switch
            {
                1 => "Common",
                2 => "Rare",
                3 => "Epic",
                4 => "Legendary",
                _ => "Unknown"
            };
        }
    }
}

