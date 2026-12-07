using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(ShopRepository repository, ProductCache cache) : ControllerBase
{
    private const int ForeignKeyViolation = 547;

    [HttpGet]
    public ActionResult<IReadOnlyList<Product>> GetAll() => Ok(cache.GetAll());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id) =>
        await repository.GetByIdAsync(id) is { } product ? product : NotFound();

    [HttpPost]
    public async Task<ActionResult<Product>> Create(ProductInput input)
    {
        var id = await repository.CreateAsync(input);
        cache.Clear();
        return CreatedAtAction(nameof(GetById), new { id },
            new Product(id, input.Name, input.Price, input.Stock));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductInput input)
    {
        if (!await repository.UpdateAsync(id, input)) return NotFound();
        cache.Clear();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await repository.DeleteAsync(id)) return NotFound();
        }
        catch (SqlException ex) when (ex.Number == ForeignKeyViolation)
        {
            return Conflict(new { message = "Product has orders and cannot be deleted." });
        }
        cache.Clear();
        return NoContent();
    }
}
