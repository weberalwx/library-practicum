using Interfaces;
using Xunit;

namespace Lab02.Tests;

public class InterfaceTests
{
    [Fact]
    public void MoveAddsTheOffset()
    {
        var p = new Point(2, 5);
        ((IMovable)p).Move(3, -1);
        Assert.Equal((5, 4), (p.X, p.Y));
    }

    [Fact]
    public void ShapesUseTheSameContract()
    {
        IShape[] shapes = [new Circle(3), new Rectangle(4, 5), new Cube(2)];
        Assert.Equal(9 * Math.PI, shapes[0].GetArea(), 8);
        Assert.Equal(6 * Math.PI, shapes[0].GetPerimeter(), 8);
        Assert.Equal(20, shapes[1].GetArea());
        Assert.Equal(18, shapes[1].GetPerimeter());
        Assert.Equal(24, shapes[2].GetArea());
        Assert.Equal(24, shapes[2].GetPerimeter());
        Assert.Equal(8, ((I3DShape)shapes[2]).GetVolume());
    }

    [Fact]
    public void PrinterOnlyProvidesPrinting()
    {
        Assert.IsNotAssignableFrom<IScanner>(new Printer());
        Assert.IsAssignableFrom<IFax>(new MultifunctionDevice());
    }

    [Fact]
    public void PaymentRejectsZero() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Demo.ProcessPayment(new Cash(), 0));

    [Fact]
    public void WorkAppendsBothLines()
    {
        var path = Path.GetTempFileName();
        try
        {
            Demo.DoWork(new FileLogger(path));
            Assert.Equal(new[] { "Начало работы", "Работа завершена" }, File.ReadAllLines(path));
        }
        finally { File.Delete(path); }
    }
}
