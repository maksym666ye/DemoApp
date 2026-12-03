Console.Write("Введіть ваше імя: ");
string? userName = Console.ReadLine();

Console.Write("Введіть ваш вік: ");
int age = int.Parse(Console.ReadLine() ?? "0");
string status = age >= 18 ? "повнолітній" : "неповнолітній";

Console.WriteLine($"Вітаю {userName} Ваш вік: {age} ({status}).");