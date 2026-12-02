
Console.Write("Введите A: ");
int A = int.Parse(Console.ReadLine());
Console.Write("Введите B: ");
int B = int.Parse(Console.ReadLine());
Console.Write("Введите C: ");
int C = int.Parse(Console.ReadLine());
Console.Write("Введите D: ");
int D = int.Parse(Console.ReadLine());
int count = 0;
if (A % 2 == 0) count++;
if (B % 2 == 0) count++;
if (C % 2 == 0) count++;
if (D % 2 == 0) count++;
if (count == 2)
Console.WriteLine("Ровно два числа четные");
else
Console.WriteLine("Не ровно два числа четные");
    