namespace UHarchi.Models;

/// <summary>
/// Полуфабрикаты: пельмени, котлеты, замороженные блюда и т.п.
/// </summary>
public class SemiFinishedProduct : FoodProduct
{
    public SemiFinishedProduct(string name, decimal price, NutritionalElement nutrient)
        : base(name, price, nutrient) { }
}
