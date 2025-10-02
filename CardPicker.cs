class CardPicker {
    static Random random = new();
    public static string[] PickRandomCards(int num) {
        string[] pickedCards = new string[num];
        for (int i = 0; i < num; i++) {
            pickedCards[i] = RandomValue() + " " + RandomSuit();
        }
        return pickedCards;
    }

    private static string RandomSuit() {
        int value = random.Next(1, 14);
        if (value == 1) return "Туз";
        if (value == 11) return "Валет";
        if (value == 12) return "Дама";
        if (value == 13) return "Король";
        return value.ToString();
    }

    private static string RandomValue() {
        int value = random.Next(1, 5);
        if (value == 1) return "пик";
        if (value == 2) return "червей";
        if (value == 3) return "треф";
        return "бубен";
    }

}