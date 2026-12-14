using Library.BLL;
using Library.DAL;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
using var database = new LoanStore();
var library = new Circulation(database);
var start = new DateOnly(2026, 12, 1);
Console.WriteLine($"В фонде свободно: {library.Available(1)}");
var due = library.Issue(1, 1, 1, start);
Console.WriteLine($"A-101 выдан до {due:dd.MM.yyyy}. Свободно: {library.Available(1)}");
try
{
    library.Issue(1, 2, 1, start);
    throw new Exception("Повторная выдача не заблокирована");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Отказ: {ex.Message}");
}
library.Return(1, start.AddDays(9));
Console.WriteLine($"После возврата свободно: {library.Available(1)}");
if (library.Available(1) != 2 || due != start.AddDays(14))
    throw new Exception("Проверка остатка или срока не пройдена");
library.Issue(1, 2, 1, start.AddDays(10));
Console.WriteLine($"A-101 выдан второму читателю. Свободно: {library.Available(1)}");
if (library.Available(1) != 1) throw new Exception("Ошибка после повторной выдачи");
