 class Player{
    private int hp = 100;
    public void TakeDamage(int damage) {
        if (damage > 0) {
            hp -= damage;
            Console.WriteLine($"Персонаж получил {damage} урона, осталось {hp} здоровья");
        }
    }
    public int GetHp() {
        return hp;
    }
}

