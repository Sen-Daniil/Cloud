namespace UHarchi.Domain;

public class SemiFinishedProduct : FoodProduct
{
    public SemiFinishedProduct(string name, decimal price, Nutrient nutrient)
        : base(name, price, nutrient) { }
}
