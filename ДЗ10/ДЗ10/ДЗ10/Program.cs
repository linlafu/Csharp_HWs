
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