using System.ComponentModel.DataAnnotations;

namespace ShopApi.Models;

public record Product(int Id, string Name, decimal Price, int Stock);

public record ProductInput(
    [Required, StringLength(100)] string Name,
    [Range(0.01, 99999999)] decimal Price,
    [Range(0, int.MaxValue)] int Stock);

public record OrderInput(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, int.MaxValue)] int Quantity);
