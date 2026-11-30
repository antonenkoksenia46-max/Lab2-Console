Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

string[] questions =
{
    "Які кольори має прапор України?",
    "В якому місті знаходиться ДТЕУ?",
    "Яка столиця Франції?",
    "Скільки днів у тижні?",
    "Яка планета найближча до Сонця?"
};

string[][] answers =
{
    new[] { "жовтий і блакитний", "червоний і зелений", "чорний і жовтий", "зелений і фіолетовий" },
    new[] { "Вінниця", "Київ", "Львів", "Одеса" },
    new[] { "Берлін", "Мадрид", "Париж", "Рим" },
    new[] { "5", "6", "7", "8" },
    new[] { "Венера", "Меркурій", "Земля", "Марс" }
};

int[] correct = { 1, 2, 3, 3, 2 };

int score = 0;

for (int i = 0; i < questions.Length; i++)
{
    Console.WriteLine($"Current User Score: {score}");
    Console.WriteLine($"Питання {i + 1}, {questions[i]}");
    Console.WriteLine();

    for (int j = 0; j < 4; j++)
        Console.WriteLine($"{j + 1}. {answers[i][j]}");

    Console.Write("Ваша відповідь: ");
    int choice;
    while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
        Console.Write("Введіть число від 1 до 4: ");

    if (choice == correct[i])
    {
        score += 100;
        Console.WriteLine("Correct answer");
        Console.WriteLine();
    }
    else
    {
        Console.WriteLine("Wrong Answer");
        Console.WriteLine($"Кінець гри. Ваш рахунок: {score}");
        return;
    }
}

Console.WriteLine($"Вітаю, ви відповіли на всі питання! Фінальний рахунок: {score}");
