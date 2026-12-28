using BlazorCustomErrorPages.Models;

namespace BlazorCustomErrorPages.Services;

public sealed class ProductService
{
    private readonly IReadOnlyList<Product> products =
    [
        new(1, "Trail Backpack", "A lightweight day pack for everyday adventures.", 79.00m, "#2563eb"),
        new(2, "Steel Water Bottle", "Double-wall bottle that keeps drinks cold for hours.", 24.00m, "#059669"),
        new(3, "Wireless Headphones", "Comfortable headphones with clear, balanced sound.", 149.00m, "#7c3aed"),
        new(4, "Everyday Sneakers", "A versatile pair for work, travel, and weekends.", 96.00m, "#ea580c")
    ];

    public IReadOnlyList<Product> GetProducts() => products;

    public Product? GetProduct(int id) => products.SingleOrDefault(product => product.Id == id);
}
