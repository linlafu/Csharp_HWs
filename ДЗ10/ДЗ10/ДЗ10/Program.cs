
GameTimer timer = new GameTimer(3);

timer.TimeUp += () => Console.WriteLine("Время вышло!");
timer.Tick();
timer.Tick();
timer.Tick();


Weapon weapon = new Weapon();

weapon.DamageModifier = dmg => dmg * 2;
Console.WriteLine(weapon.Attack(10));
weapon.DamageModifier = dmg => dmg + 5;
Console.WriteLine(weapon.Attack(10));



Monster monster = new Monster("Гоблин", 30);

monster.Died += name => Console.WriteLine($"[Лог] Монстр {name} убит");
monster.Died += name => Console.WriteLine($"[Опыт] +50 за {name}");

monster.TakeDamage(15);
monster.TakeDamage(20);