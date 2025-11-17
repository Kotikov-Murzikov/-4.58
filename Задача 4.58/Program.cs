
Console.Write("Введите число a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число c: ");
double c = Convert.ToDouble(Console.ReadLine());

//double i;
//i = a % b;

if (a == b || a == c || b == c)
{
    Console.WriteLine($"Одна пара есть.");
}
else
{
    Console.WriteLine($"Другое.");
}