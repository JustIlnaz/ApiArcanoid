using Microsoft.AspNetCore.Mvc;
using TestWebApi321.Interfaces;

namespace TestWebApi321.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShopController : ControllerBase
    {
        private readonly ISkinShopService _skinShopService;

        public ShopController(ISkinShopService skinShopService)
        {
            _skinShopService = skinShopService;
        }

        [HttpGet("skins")]
        public async Task<IActionResult> GetAvailableSkins()
        {
            return await _skinShopService.GetAvailableSkinsAsync();
        }

        [HttpGet("my-skins")]
        public async Task<IActionResult> GetUserSkins([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _skinShopService.GetUserSkinsAsync(userId);
        }

        [HttpPost("purchase-skin")]
        public async Task<IActionResult> PurchaseSkin([FromQuery] int userId, [FromBody] PurchaseSkinRequest request)
        {
            if (request == null || request.SkinId <= 0)
                return BadRequest(new { error = "Некорректный ID скина", status = false });

            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _skinShopService.PurchaseSkinAsync(userId, request.SkinId);
        }

        [HttpPost("equip-skin")]
        public async Task<IActionResult> EquipSkin([FromQuery] int userId, [FromBody] EquipSkinRequest request)
        {
            if (request == null || request.UserSkinId <= 0)
                return BadRequest(new { error = "Некорректный ID скина пользователя", status = false });

            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _skinShopService.EquipSkinAsync(userId, request.UserSkinId);
        }

        [HttpPost("unequip-skin")]
        public async Task<IActionResult> UnequipSkin([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest(new { error = "UserId не передан", status = false });

            return await _skinShopService.UnequipSkinAsync(userId);
        }
    }

    public class PurchaseSkinRequest
    {
        public int SkinId { get; set; }
    }

    public class EquipSkinRequest
    {
        public int UserSkinId { get; set; }
    }
}

