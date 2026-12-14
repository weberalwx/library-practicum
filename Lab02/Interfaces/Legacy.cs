namespace Interfaces.Legacy;

// До разделения интерфейса два метода каждого устройства бесполезны.
public interface IDevice
{
    void Print();
    void Scan();
    void Fax();
}

public sealed class Printer : IDevice
{
    public void Print() => Console.WriteLine("Печать");
    public void Scan() { }
    public void Fax() { }
}

public sealed class Scanner : IDevice
{
    public void Print() { }
    public void Scan() => Console.WriteLine("Сканирование");
    public void Fax() { }
}
