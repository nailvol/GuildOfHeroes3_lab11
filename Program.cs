// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);
// Hero alexander = new Hero("   Александр   ", 150);

// alexander.TakeDamage(10);
// alexander.Heal(10);

// Console.WriteLine(">>> Участники готовы <<<");
// Console.WriteLine();
// Console.WriteLine(yaroslav.GetInfo());
// Console.WriteLine();
// Console.WriteLine(anastasia.GetInfo());
// Console.WriteLine();
// Console.WriteLine(artem.GetInfo());
// Console.WriteLine();
// Console.WriteLine(alexander.GetInfo());
// Console.WriteLine($"Предел здоровья Александра: {alexander.MaxHealth}");

Game cyberpunk = new Game("   Cyberpunk 2077   ", "2020", "RPG", -5);
Game witcher = new Game("The Witcher 3", "2015", "RPG", 9.5);

Console.WriteLine("До изменения:");
cyberpunk.PrintInfo();
Console.WriteLine();
witcher.PrintInfo();

cyberpunk.updateRating(8.5);
cyberpunk.updateRating(15.0);

Console.WriteLine();
Console.WriteLine("После изменения:");
cyberpunk.PrintInfo();
Console.WriteLine();
witcher.PrintInfo();
