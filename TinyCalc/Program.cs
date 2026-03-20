Console.WriteLine("== Tiny Calculator ==");

int a=5, b=10;

Console.Write("Erster Operand: ");
Console.ForegroundColor = ConsoleColor.Green;
a = int.Parse(Console.ReadLine());

Console.ResetColor();

Console.Write("Zweiter Operand: ");
Console.ForegroundColor = ConsoleColor.Magenta;
b = int.Parse(Console.ReadLine());

Console.ResetColor();

Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
if ( b == 0 ) Console.WriteLine($"{a}/{b} ist undefiniert");
else Console.WriteLine($"{a} / {b} = {a / b}");
