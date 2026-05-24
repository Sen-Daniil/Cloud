using UHarchi;
using UHarchi.Models;

// Демонстрация работы информационной системы U-Harchi.

var market = new UMarket();

// Непродовольственные товары.
market.Add(new NonFoodProduct("Тетрадь", 60));
market.Add(new NonFoodProduct("Ручка", 35));

// Снеки.
market.Add(new Snack("Чипсы Lay's", 95, NutritionalElement.Fat));
market.Add(new Snack("Шоколадный батончик Snickers", 80, NutritionalElement.Carbohydrate));
market.Add(new Snack("Орешки солёные", 120, NutritionalElement.Protein));
market.Add(new Snack("Сухарики", 50, NutritionalElement.Carbohydrate));

// Полуфабрикаты.
market.Add(new SemiFinishedProduct("Пельмени", 250, NutritionalElement.Protein));
market.Add(new SemiFinishedProduct("Картофель фри замороженный", 180, NutritionalElement.Carbohydrate));
market.Add(new SemiFinishedProduct("Котлеты куриные", 220, NutritionalElement.Protein));

// Продукты для приготовления.
market.Add(new CookingIngredient("Гречка", 90, NutritionalElement.Carbohydrate));
market.Add(new CookingIngredient("Куриная грудка", 320, NutritionalElement.Protein));
market.Add(new CookingIngredient("Подсолнечное масло", 140, NutritionalElement.Fat));

// --- Сценарий 1: корзина из всех продовольственных товаров ---
Console.WriteLine("=== Сценарий 1: корзина любых продовольственных товаров ===");
var fullCart = new Cart<FoodProduct>();
fullCart.Add(market.Filter<Snack>().First(s => s.Nutrient == NutritionalElement.Fat));
fullCart.Add(market.Filter<Snack>().First(s => s.Nutrient == NutritionalElement.Carbohydrate));

PrintCart(fullCart);
if (fullCart.Balance(market, out var message1))
    Console.WriteLine($"[OK] {message1}");
else
    Console.WriteLine($"[ERROR] {message1}");
PrintCart(fullCart);

// --- Сценарий 2: корзина только из снеков, балансировка возможна ---
Console.WriteLine("\n=== Сценарий 2: корзина из снеков (балансировка возможна) ===");
var snackCart = new Cart<Snack>();
foreach (var snack in market.Filter<Snack>().Where(s => s.Nutrient == NutritionalElement.Carbohydrate))
    snackCart.Add(snack);

PrintCart(snackCart);
if (snackCart.Balance(market, out var message2))
    Console.WriteLine($"[OK] {message2}");
else
    Console.WriteLine($"[ERROR] {message2}");
PrintCart(snackCart);

// --- Сценарий 3: корзина из полуфабрикатов, нет жиров среди полуфабрикатов ---
Console.WriteLine("\n=== Сценарий 3: корзина из полуфабрикатов (балансировка невозможна) ===");
var semiCart = new Cart<SemiFinishedProduct>();
foreach (var item in market.Filter<SemiFinishedProduct>())
    semiCart.Add(item);

PrintCart(semiCart);
if (semiCart.Balance(market, out var message3))
    Console.WriteLine($"[OK] {message3}");
else
    Console.WriteLine($"[ERROR] {message3}");

// --- Сценарий 4: типобезопасность ---
Console.WriteLine("\n=== Сценарий 4: демонстрация типобезопасности ===");
var ingredientCart = new Cart<CookingIngredient>();
// ingredientCart.Add(new NonFoodProduct(...));  // не скомпилируется — это и есть типобезопасность.
// ingredientCart.Add(new Snack(...));           // не скомпилируется — корзина именно для продуктов для приготовления.
foreach (var item in market.Filter<CookingIngredient>())
    ingredientCart.Add(item);

PrintCart(ingredientCart);
if (ingredientCart.Balance(market, out var message4))
    Console.WriteLine($"[OK] {message4}");
else
    Console.WriteLine($"[ERROR] {message4}");

static void PrintCart<T>(Cart<T> cart) where T : FoodProduct
{
    Console.WriteLine($"Корзина<{typeof(T).Name}> ({cart.Items.Count} поз., итого {cart.TotalPrice:0.00} руб.):");
    foreach (var item in cart.Items)
        Console.WriteLine($"  - {item}");
}
