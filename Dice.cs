class Dice
{
    private int _sides;

    public Dice(int sides = 6)
    {
        _sides = sides;
    }

    public int Roll()
    {
        Random random = new();
        return random.Next(1, _sides + 1);
    }

    public string PrintInfo()
    {
        return $"{_sides}-гранный кубик";
    }
}