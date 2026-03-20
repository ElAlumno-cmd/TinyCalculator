Console.WriteLine("== Tiny Calculator ==");

int a=5, b=10;

Console.Write("Erster Summand: ");
a = int.Parse(Console.ReadLine());

Console.Write("Zweiter Summand: ");
b = int.Parse(Console.ReadLine());

Console.WriteLine($"{a} + {b} = {a+b}");
