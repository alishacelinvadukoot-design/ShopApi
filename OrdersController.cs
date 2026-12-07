using Microsoft.AspNetCore.Mvc;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(ShopRepository repository, ProductCache cache) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Place(OrderInput input)
    {
        if (await repository.PlaceOrderAsync(input) is not { } orderId)
            return Conflict(new { message = "Product not found or not enough stock." });

        cache.Clear();
        return StatusCode(StatusCodes.Status201Created, new { orderId });
    }
}
