namespace Interfaces;

public interface IPrinter { void Print(); }
public interface IScanner { void Scan(); }
public interface IFax { void Fax(); }

public sealed class Printer : IPrinter
{
    public void Print() => Console.WriteLine("Печать");
}

public sealed class Scanner : IScanner
{
    public void Scan() => Console.WriteLine("Сканирование");
}

public sealed class MultifunctionDevice : IPrinter, IScanner, IFax
{
    public void Print() => Console.WriteLine("МФУ: печать");
    public void Scan() => Console.WriteLine("МФУ: сканирование");
    public void Fax() => Console.WriteLine("МФУ: отправка факса");
}
