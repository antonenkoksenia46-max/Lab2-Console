Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть рік: ");

if (!int.TryParse(Console.ReadLine(), out int year))
{
    Console.WriteLine("Помилка: потрібно ввести ціле число.");
    return;
}

bool isLeap = (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;

if (isLeap)
    Console.WriteLine($"{year} - високосний рік");
else
    Console.WriteLine($"{year} - не високосний рік");
