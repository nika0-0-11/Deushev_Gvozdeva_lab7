class Student {
    public string name;
    public int age;
    public string group;

    public Student() {
        Console.WriteLine("Создание студента: \n");
        name = "Неизвесно";
        age = 18;
        group = "Неизвестно";
    }

    public Student(string yourName) {
        name = yourName;
        age = 18;
        group = "Неизвестно";
    }

    public Student(string yourName, int yourAge) {;
        name = yourName;
        age = yourAge;
        group = "Неизвестно";
    }

    public Student(string name, int age, string group) {
        this.name = name;
        this.age = age;
        this.group = group;
    }

    public void PrintInfo() {
        Console.WriteLine($"Имя -  {name}, Возраст - {age}, Группа - {group}");
    }

    public bool IsAdilt() {
        return age >= 18;
    }
}

class Student2 {
    public string name;
    public int age;
    public string group;
    public void PrintInfo2() {
        Console.WriteLine($"Имя -  {name}, Возраст - {age}, Группа - {group}");
    }

}