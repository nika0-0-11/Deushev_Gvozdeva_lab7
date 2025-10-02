class Character
{
    public int health;
    public int mana;

    public Character(int health, int mana)
    {
        this.health = health;
        this.mana = mana;
    }

    public void Attack()
    {
        Console.WriteLine("Персонаж атакует");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Здоровье: {health}, Мана: {mana}");
    }
}