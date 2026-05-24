namespace UHarchi.Models;

/// <summary>
/// Продукты для приготовления: крупы, мука, масло, овощи и т.п.
/// </summary>
public class CookingIngredient : FoodProduct
{
    public CookingIngredient(string name, decimal price, NutritionalElement nutrient)
        : base(name, price, nutrient) { }
}
