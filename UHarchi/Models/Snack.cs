namespace UHarchi.Models;

/// <summary>
/// Снеки: чипсы, шоколадные батончики, сухарики и т.п.
/// </summary>
public class Snack : FoodProduct
{
    public Snack(string name, decimal price, NutritionalElement nutrient)
        : base(name, price, nutrient) { }
}
