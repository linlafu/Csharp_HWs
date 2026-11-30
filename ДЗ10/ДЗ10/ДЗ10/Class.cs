
public class GameTimer
{
    private int seconds;

    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }
    public void Tick()
    {
        if (seconds <= 0)
            return;
        seconds--;
        if (seconds == 0)
            TimeUp?.Invoke();
    }
}

public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        if (DamageModifier != null)
            return DamageModifier(baseDamage);

        return baseDamage;
    }
}