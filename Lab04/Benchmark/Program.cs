using System.Diagnostics;
using System.Globalization;
using Returns;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var service = new ReturnService();
var due = new DateOnly(2024, 2, 28);
var books = new[]
{
    new Loan(due.AddDays(-14), due, BookKind.Regular),
    new Loan(due.AddDays(-14), due, BookKind.Rare)
};
var sample = (from book in books
              from delay in Enumerable.Range(-7, 188)
              select (book, day: due.AddDays(delay))).ToArray();
const int repeats = 1000;
// Daily fees before saturation plus all days at the 300 rouble cap.
const long expected = repeats * (5L * 59 * 60 / 2 + 121 * 300
                              + 15L * 19 * 20 / 2 + 161 * 300);

long Run()
{
    long total = 0;
    for (int i = 0; i < repeats; i++)
        foreach (var (book, day) in sample)
            total += service.Fee(book, day);

    return total;
}

for (int i = 0; i < 3; i++)
    Run();

var log = new List<string>();
void Report(string line)
{
    Console.WriteLine(line);
    log.Add(line);
}

var times = new double[9];
Report($"Operations per run: {sample.Length * repeats}");
for (int i = 0; i < times.Length; i++)
{
    long start = Stopwatch.GetTimestamp();
    long sum = Run();
    times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    if (sum != expected)
        throw new InvalidOperationException($"Unexpected total: {sum}");
    Report($"Run {i + 1}: {times[i]:F3} ms, sum={sum}");
}
Array.Sort(times);
Report($"Median: {times[times.Length / 2]:F3} ms");

if (args.Contains("--save"))
{
    var file = Path.Combine(AppContext.BaseDirectory, "timing.txt");
    File.WriteAllLines(file, log);
    Console.WriteLine($"Saved: {file}");
}
