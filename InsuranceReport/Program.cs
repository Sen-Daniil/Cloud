using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

[AttributeUsage(AttributeTargets.Property)]
public class HideInReportAttribute : Attribute { }

public class Car
{
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }

    [HideInReport]
    public string Risk { get; set; } = "Средний";
}

public class Animal
{
    public string Species { get; set; }
    public string Name { get; set; }
    public double Weight { get; set; }
    public double Age { get; set; }

    [HideInReport]
    public string Risk { get; set; } = "Низкий";
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    [HideInReport]
    public string Risk { get; set; } = "Высокий";
}

public class ConsoleReport
{
    public void GenerateReport<T>(IEnumerable<T> collection, IEnumerable<string> propertiesToExclude, string format)
    {
        if (collection == null || !collection.Any())
        {
            Console.WriteLine("Коллекция пуста");
            return;
        }

        Type type = typeof(T);
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !Attribute.IsDefined(p, typeof(HideInReportAttribute)))
            .ToList();

        if (propertiesToExclude != null)
        {
            properties = properties.Where(p => !propertiesToExclude.Contains(p.Name)).ToList();
        }

        foreach (var item in collection)
        {
            Console.WriteLine($"Тип объекта: {type.Name}");
            if (format == "Vertical")
                PrintVertical(item, properties);
            else if (format == "Horizontal")
                PrintHorizontal(item, properties);
            Console.WriteLine("---");
        }
    }

    private void PrintVertical(object item, List<PropertyInfo> properties)
    {
        foreach (var prop in properties)
        {
            string value = GetPropertyValue(item, prop);
            Console.WriteLine($"  {prop.Name} ({prop.PropertyType.Name}): {value}");
        }
    }

    private void PrintHorizontal(object item, List<PropertyInfo> properties)
    {
        var values = new List<string>();
        foreach (var prop in properties)
        {
            string value = GetPropertyValue(item, prop);
            values.Add($"{prop.Name}={value}");
        }
        Console.WriteLine($"  {string.Join(", ", values)}");
    }

    private string GetPropertyValue(object item, PropertyInfo prop)
    {
        try
        {
            object value = prop.GetValue(item);
            if (value == null)
                return "Значение отсутствует";
            return value.ToString();
        }
        catch
        {
            return "Ошибка получения значения";
        }
    }
}

class Program
{
    static void Main()
    {
        ConsoleReport report = new ConsoleReport();
        List<Car> cars = new List<Car>();
        List<Person> people = new List<Person>();
        List<Animal> animals = new List<Animal>();

        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== СИСТЕМА ГЕНЕРАЦИИ ОТЧЕТОВ ===");
            Console.WriteLine($"В базе: автомобилей — {cars.Count}, людей — {people.Count}, животных — {animals.Count}");
            Console.WriteLine();
            Console.WriteLine("1. Добавить автомобиль (Car)");
            Console.WriteLine("2. Добавить человека (Person)");
            Console.WriteLine("3. Добавить животное (Animal)");
            Console.WriteLine("4. Сгенерировать отчет");
            Console.WriteLine("5. Выход");
            Console.Write("\nВаш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCar(cars);
                    break;
                case "2":
                    AddPerson(people);
                    break;
                case "3":
                    AddAnimal(animals);
                    break;
                case "4":
                    GenerateReportFlow(report, cars, people, animals);
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Неверный выбор! Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static string ReadString(string prompt)
    {
        Console.Write(prompt);
        string value = Console.ReadLine();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value))
                return value;
            Console.WriteLine("Введите целое число.");
        }
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Replace(',', '.');
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                return value;
            Console.WriteLine("Введите число.");
        }
    }

    static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Replace(',', '.');
            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
                return value;
            Console.WriteLine("Введите число.");
        }
    }

    static void AddCar(List<Car> cars)
    {
        Console.Clear();
        Console.WriteLine("=== Добавление автомобиля ===");
        var car = new Car
        {
            Model = ReadString("Модель (Enter — пропустить): "),
            Year = ReadInt("Год выпуска: "),
            Price = ReadDecimal("Цена: ")
        };
        string risk = ReadString("Риск (Низкий/Средний/Высокий, по умолчанию Средний): ");
        if (risk != null) car.Risk = risk;

        cars.Add(car);
        Console.WriteLine("\nАвтомобиль добавлен. Нажмите Enter...");
        Console.ReadLine();
    }

    static void AddPerson(List<Person> people)
    {
        Console.Clear();
        Console.WriteLine("=== Добавление человека ===");
        var person = new Person
        {
            Name = ReadString("Имя (Enter — пропустить): "),
            Age = ReadInt("Возраст: "),
            City = ReadString("Город (Enter — пропустить): ")
        };
        string risk = ReadString("Риск (Низкий/Средний/Высокий, по умолчанию Высокий): ");
        if (risk != null) person.Risk = risk;

        people.Add(person);
        Console.WriteLine("\nЧеловек добавлен. Нажмите Enter...");
        Console.ReadLine();
    }

    static void AddAnimal(List<Animal> animals)
    {
        Console.Clear();
        Console.WriteLine("=== Добавление животного ===");
        var animal = new Animal
        {
            Species = ReadString("Вид (Enter — пропустить): "),
            Name = ReadString("Кличка (Enter — пропустить): "),
            Weight = ReadDouble("Вес: "),
            Age = ReadDouble("Возраст: ")
        };
        string risk = ReadString("Риск (Низкий/Средний/Высокий, по умолчанию Низкий): ");
        if (risk != null) animal.Risk = risk;

        animals.Add(animal);
        Console.WriteLine("\nЖивотное добавлено. Нажмите Enter...");
        Console.ReadLine();
    }

    static void GenerateReportFlow(ConsoleReport report, List<Car> cars, List<Person> people, List<Animal> animals)
    {
        Console.Clear();
        Console.WriteLine("Выберите тип объектов для отчета:");
        Console.WriteLine("1. Автомобили (Car)");
        Console.WriteLine("2. Люди (Person)");
        Console.WriteLine("3. Животные (Animal)");
        Console.WriteLine("4. Назад");
        Console.Write("\nВаш выбор: ");
        string choice = Console.ReadLine();

        if (choice == "4") return;

        object selectedCollection = null;
        string collectionName = "";
        Type type = null;

        switch (choice)
        {
            case "1":
                selectedCollection = cars;
                collectionName = "Автомобили (Car)";
                type = typeof(Car);
                break;
            case "2":
                selectedCollection = people;
                collectionName = "Люди (Person)";
                type = typeof(Person);
                break;
            case "3":
                selectedCollection = animals;
                collectionName = "Животные (Animal)";
                type = typeof(Animal);
                break;
            default:
                Console.WriteLine("Неверный выбор! Нажмите Enter...");
                Console.ReadLine();
                return;
        }

        Console.Clear();
        Console.WriteLine($"Выбрано: {collectionName}");
        Console.WriteLine("\nВыберите формат вывода:");
        Console.WriteLine("1. Вертикальный (каждое свойство с новой строки)");
        Console.WriteLine("2. Горизонтальный (все свойства в одной строке)");
        Console.Write("\nВаш выбор: ");
        string formatChoice = Console.ReadLine();
        string format = formatChoice == "1" ? "Vertical" : "Horizontal";

        Console.Clear();
        Console.WriteLine($"Выбрано: {collectionName}");
        Console.WriteLine($"Формат: {(format == "Vertical" ? "Вертикальный" : "Горизонтальный")}");

        var availableProperties = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !Attribute.IsDefined(p, typeof(HideInReportAttribute)))
            .ToList();

        Console.WriteLine("\nДоступные свойства для вывода:");
        for (int i = 0; i < availableProperties.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {availableProperties[i].Name}");
        }

        Console.WriteLine("\nВведите номера свойств, которые нужно исключить (через пробел).");
        Console.WriteLine("Если не хотите исключать ничего, просто нажмите Enter:");
        Console.Write("> ");
        string excludeInput = Console.ReadLine();

        List<string> propertiesToExclude = new List<string>();
        if (!string.IsNullOrWhiteSpace(excludeInput))
        {
            string[] numbers = excludeInput.Split(' ');
            foreach (string num in numbers)
            {
                if (string.IsNullOrWhiteSpace(num)) continue;
                if (int.TryParse(num, out int index) && index >= 1 && index <= availableProperties.Count)
                {
                    propertiesToExclude.Add(availableProperties[index - 1].Name);
                }
            }
        }

        if (propertiesToExclude.Any())
            Console.WriteLine($"\nИсключенные свойства: {string.Join(", ", propertiesToExclude)}");
        else
            Console.WriteLine("\nСвойства не исключаются");

        Console.WriteLine("\n=== ОТЧЕТ ===\n");

        if (selectedCollection is List<Car> carList)
            report.GenerateReport(carList, propertiesToExclude, format);
        else if (selectedCollection is List<Person> personList)
            report.GenerateReport(personList, propertiesToExclude, format);
        else if (selectedCollection is List<Animal> animalList)
            report.GenerateReport(animalList, propertiesToExclude, format);

        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
}
