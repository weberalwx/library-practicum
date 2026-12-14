namespace Interfaces;

public interface IPayable { void Pay(decimal amount); }
public sealed class CreditCard : IPayable
{
    public void Pay(decimal amount) => Console.WriteLine($"Карта: {amount:F2}");
}

public sealed class Cash : IPayable
{
    public void Pay(decimal amount) => Console.WriteLine($"Наличные: {amount:F2}");
}

public interface ILogger { void Log(string message); }
public sealed class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}

public sealed class FileLogger(string path) : ILogger
{
    public void Log(string message) =>
        File.AppendAllText(path, message + Environment.NewLine);
}

public static class Demo
{
    public static void DrawAll(List<IDrawable> shapes)
    {
        foreach (var shape in shapes) shape.Draw();
    }

    public static void PrintShapeInfo(IShape shape) =>
        Console.WriteLine($"S = {shape.GetArea():F2}, P = {shape.GetPerimeter():F2}");

    public static void ProcessPayment(IPayable method, decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        method.Pay(amount);
    }

    public static void DoWork(ILogger logger)
    {
        logger.Log("Начало работы");
        logger.Log("Работа завершена");
    }
}
