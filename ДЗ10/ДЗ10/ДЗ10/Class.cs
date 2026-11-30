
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

public class Monster
{
    public string Name { get; }
    public int HP { get; private set; }

    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }
    public void TakeDamage(int damage)
    {
        if (HP <= 0)
            return;

        HP -= damage;

        if (HP < 0)
            HP = 0;

        if (HP == 0)
            Died?.Invoke(Name);
    }
}