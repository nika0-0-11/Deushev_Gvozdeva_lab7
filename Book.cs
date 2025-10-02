class Book {
    public string title;
    public string author;
    public int year;
    public bool isAvailabe;

    public Book() {
        title = "Неизвестно";
        author = "Неизвестно";
        year = 0;
        isAvailabe = false;
    }

    public Book(string title, string author, int year, bool isAvailabe) {
        this.title = title;
        this.author = author;
        this.year = year;
        this.isAvailabe = isAvailabe;
    }

    public void PrintInfo()
    {
        string avaialability;
        if (isAvailabe == true){ avaialability = "Да"; }
        else { avaialability = "Нет"; }

        Console.WriteLine($"Название: \"{title}\", Автор: {author}, Год: {year}, Доступно: {avaialability}");
    }
}