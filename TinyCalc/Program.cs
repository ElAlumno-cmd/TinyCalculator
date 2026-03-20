using System.ComponentModel.Design;

Console.WriteLine("== Tiny Calculator ==");

int a=5, b=10;

Console.Write("Erster Operand: ");
a = int.Parse(Console.ReadLine());

Console.Write("Zweiter Operand: ");
b = int.Parse(Console.ReadLine());

Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
if ( b == 0 ) Console.WriteLine($"{a}/{b} ist undefiniert");
else Console.WriteLine($"{a} / {b} = {a / b}");
