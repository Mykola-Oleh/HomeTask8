using System;

//
//Task 1
//

public class Item
{

}
public class Order
{
    private List<Item> itemList;
    internal List<Item> ItemList
    {
        get
        {
            return itemList;
        }
        set
        {
            itemList = value;
        }
    }

    public void AddItem(Item item) { /* ... */ }
    public void DeleteItem(Item item) { /* ... */ }
    public List<Item> GetItems() { return itemList; }
}

public class OrderCalculator
{
    public double CalculateTotalSum(Order order) { /* ... */ return 0; }
}

public class OrderPresenter
{
    public void PrintOrder(Order order) { /* ... */ }
    public void ShowOrder(Order order) { /* ... */ }
}

public class OrderRepository
{
    public void Save(Order order) { /* ... */ }
    public Order Load(int orderId) { /* ... */ return null; }
    public void Update(Order order) {/*...*/}
    public void Delete(Order order) {/*...*/}
}

//
//Task 2
//

public interface ILogger
{
    void Log(string message);
}
public class Email
{
    public String Theme { get; set; }
    public String From { get; set; }
    public String To { get; set; }
}

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}

// 3. Клас EmailSender тепер залежить від абстракції ILogger
public class EmailSender
{
    private readonly ILogger _logger; // Залежність

    // Впровадження залежності через конструктор
    public EmailSender(ILogger logger)
    {
        _logger = logger;
    }

    public void Send(Email email)
    {
        // ... sending...
        string logMessage = $"Email from '{email.From}' to '{email.To}' was sent";

        // Використовуємо абстракцію для логування
        _logger.Log(logMessage);
    }
}

//
//Task 3
//

public interface IShape
{
    int GetArea();
}

// 2. Клас: Прямокутник (Rectangle)
public class Rectangle : IShape
{
    public int Width { get; set; }
    public int Height { get; set; }

    public int GetArea()
    {
        return Width * Height;
    }
}

// 3. Клас: Квадрат (Square) - Не успадковує Rectangle
public class Square : IShape
{
    private int _side;

    // Квадрат має лише одну властивість для сторони
    public int Side
    {
        get { return _side; }
        set { _side = value; }
    }

    public int GetArea()
    {
        return Side * Side;
    }
}  

//
//Task 4
//

// Базовий інтерфейс для всіх товарів
public interface IProduct
{
    void SetPrice(double price);
}

// Інтерфейс для товарів, які можуть мати знижку
public interface IDiscountable
{
    void ApplyDiscount(string discount);
}

// Інтерфейс для товарів, які можуть мати промокод
public interface IPromocodeApplicable
{
    void ApplyPromocode(String promocode);
}

// Інтерфейс для товарів з кольором
public interface IColorable
{
    void SetColor(byte color);
}

// Інтерфейс для товарів з розміром
public interface ISizable
{
    void SetSize(byte size);
}

// Книга (має ціну та може мати знижку)
public class Book : IProduct, IDiscountable
{
    public void SetPrice(double price) { /* ... */ }
    public void ApplyDiscount(string discount) { /* ... */ }
}

// Одяг (має ціну, колір та розмір)
public class Clothing : IProduct, IColorable, ISizable
{
    public void SetPrice(double price) { /* ... */ }
    public void SetColor(byte color) { /* ... */ }
    public void SetSize(byte size) { /* ... */ }
}

public class Task()
{
    public static void Task2()
    {
        ILogger consoleLogger = new ConsoleLogger();
        Email e1 = new Email()
        {
            From = "Me",
            To = "Vasya",
            Theme = "Who are you?"
        };
        Email e2 = new Email()
        {
            From = "Vasya",
            To = "Me",
            Theme = "vacuum cleaners!"
        };
        Email e3 = new Email()
        {
            From = "Kolya",
            To =
        "Vasya",
            Theme = "No! Thanks!"
        };
        Email e4 = new Email()
        {
            From = "Vasya",
            To = "Me",
            Theme = "washing machines!"
        };
        Email e5 = new Email()
        {
            From = "Me",
            To = "Vasya",
            Theme = "Yes"
        };
        Email e6 = new Email()
        {
            From = "Vasya",
            To =
        "Petya",
            Theme = "+2"
        };
        EmailSender es = new EmailSender(consoleLogger);
        es.Send(e1);
        es.Send(e2);
        es.Send(e3);
        es.Send(e4);
        es.Send(e5);
        es.Send(e6);
    }
    public static void Task3()
    {
        Rectangle rect = new Rectangle
        {
            Width = 5,
            Height = 10
        };
        Console.WriteLine($"Rectangle Area (5x10): {rect.GetArea()}"); 

        Square square = new Square
        {
            Side = 10
        };
        Console.WriteLine($"Square Area (10x10): {square.GetArea()}");

        IShape shape1 = rect;
        IShape shape2 = square;

        Console.WriteLine($"Shape 1 Area (Rectangle): {shape1.GetArea()}"); 
        Console.WriteLine($"Shape 2 Area (Square): {shape2.GetArea()}"); 

        Console.ReadKey();

    }
}
public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Task 2:");
        Task.Task2();
        Console.WriteLine("Task 3:");
        Task.Task3();
        Console.ReadKey();
    }
}
