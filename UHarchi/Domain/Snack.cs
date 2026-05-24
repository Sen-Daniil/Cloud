namespace UHarchi.Domain;

public class Snack : FoodProduct
{
    public Snack(string name, decimal price, Nutrient nutrient)
        : base(name, price, nutrient) { }
}
