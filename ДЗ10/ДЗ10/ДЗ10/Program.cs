
GameTimer timer = new GameTimer(3);

timer.TimeUp += () => Console.WriteLine("Время вышло!");

timer.Tick();
timer.Tick();
timer.Tick();