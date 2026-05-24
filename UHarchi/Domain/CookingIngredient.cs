namespace UHarchi.Domain;

public class CookingIngredient : FoodProduct
{
    public CookingIngredient(string name, decimal price, Nutrient nutrient)
        : base(name, price, nutrient) { }
}
