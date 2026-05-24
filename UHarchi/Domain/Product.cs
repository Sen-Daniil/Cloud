namespace UHarchi.Domain;

public abstract class Product
{
    public string Name { get; }
    public decimal Price { get; }

    protected Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString() => $"{Name} ({Price:F2} ₽)";
}
