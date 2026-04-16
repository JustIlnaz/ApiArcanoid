using Microsoft.AspNetCore.Mvc;

namespace TestWebApi321.Interfaces
{
    public interface ISkinShopService
    {
        Task<IActionResult> GetAvailableSkinsAsync();
        Task<IActionResult> GetUserSkinsAsync(int userId);
        Task<IActionResult> PurchaseSkinAsync(int userId, int skinId);
        Task<IActionResult> EquipSkinAsync(int userId, int userSkinId);
        Task<IActionResult> UnequipSkinAsync(int userId);
    }
}
