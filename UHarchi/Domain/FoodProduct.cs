namespace UHarchi.Domain;

public abstract class FoodProduct : Product
{
    public Nutrient Nutrient { get; }

    protected FoodProduct(string name, decimal price, Nutrient nutrient)
        : base(name, price)
    {
        Nutrient = nutrient;
    }

    public override string ToString() => $"{Name} ({Price:F2} ₽, {Nutrient})";
}
