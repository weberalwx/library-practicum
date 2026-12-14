namespace Interfaces;

public interface IMovable { void Move(int x, int y); }
public interface IDrawable { void Draw(); }
public interface IShape
{
    double GetArea();
    double GetPerimeter();
}
public interface I3DShape : IShape { double GetVolume(); }

public sealed class Point(int x, int y) : IMovable
{
    public int X { get; private set; } = x;
    public int Y { get; private set; } = y;
    public void Move(int x, int y) => (X, Y) = (X + x, Y + y);
}

public sealed class Circle(double radius) : IDrawable, IShape
{
    public void Draw() => Console.WriteLine($"Круг, радиус {radius}");
    public double GetArea() => Math.PI * radius * radius;
    public double GetPerimeter() => 2 * Math.PI * radius;
}

public sealed class Rectangle(double width, double height) : IDrawable, IShape
{
    public void Draw() => Console.WriteLine($"Прямоугольник {width} x {height}");
    public double GetArea() => width * height;
    public double GetPerimeter() => 2 * (width + height);
}

public sealed class Cube(double edge) : I3DShape
{
    public double GetArea() => 6 * edge * edge;
    // Под периметром куба понимаем сумму длин всех рёбер.
    public double GetPerimeter() => 12 * edge;
    public double GetVolume() => edge * edge * edge;
}
