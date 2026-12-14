using Interfaces;
using static Interfaces.Demo;

var point = new Point(2, 5);
IMovable movable = point;
movable.Move(3, -1);
Console.WriteLine($"Точка (2, 5) после сдвига: ({point.X}, {point.Y})");

var circle = new Circle(3);
var rectangle = new Rectangle(4, 5);
DrawAll([circle, rectangle]);
PrintShapeInfo(circle);
PrintShapeInfo(rectangle);
I3DShape cube = new Cube(2);
Console.WriteLine("Куб с ребром 2");
PrintShapeInfo(cube);
Console.WriteLine($"V = {cube.GetVolume()}");

Interfaces.Legacy.IDevice oldPrinter = new Interfaces.Legacy.Printer();
oldPrinter.Scan(); // Вызов допустим, но ничего не делает.
IPrinter printer = new Printer();
IScanner scanner = new Scanner();
printer.Print();
scanner.Scan();
var mfp = new MultifunctionDevice();
mfp.Print();
mfp.Scan();
mfp.Fax();

ProcessPayment(new CreditCard(), 125.50m);
ProcessPayment(new Cash(), 80m);
DoWork(new ConsoleLogger());
DoWork(new FileLogger("work.log"));
Console.WriteLine("Журнал дополнен в work.log");
