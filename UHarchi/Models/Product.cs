namespace UHarchi.Models;

/// <summary>
/// Базовый класс для любого товара U-Market СФУ.
/// </summary>
public abstract class Product
{
    public string Name { get; }
    public decimal Price { get; }

    protected Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString() => $"{Name} ({Price:0.00} руб.)";
}
