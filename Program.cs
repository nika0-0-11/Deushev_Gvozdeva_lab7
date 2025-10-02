using System;
using System.Runtime.ExceptionServices;

namespace Program {
    internal class Program{
        static void Main(string[] args) {
            /*Student student = new();
            Console.WriteLine(student);
            student.name = "Timur";
            student.age = 17;
            student.group = "ISP-231";
            student.PrintInfo();

            Student2 student2 = new();
            student2.name = "Nika";
            student2.age = 18;
            student2.group = "ISP-231";
            student2.PrintInfo2();

            Console.WriteLine(student.IsAdilt());*/

            /*Car1 car = new();
            car.model = "audi";
            car.Accelerate(80);*/

            /*Player player = new();
            Console.WriteLine(player.GetHp());
            player.TakeDamage(55);*/

            /*Tv tv = new();
            tv.SetVolume(78);
            tv.SetVolume(105);*/

            /*Student student1 = new();
            Student student2 = new("Ника");
            Student student3 = new("Тимур", 17 );
            Student student4 = new("Ника", 18, "ISP-231");*/

            /*Person.Print();*/

            /*BankAccount1 bank = new();
            bank.Deposit(50);
            bank.Withdraw(23);*/

            /*Person bob = new(68);
            bob.CheckAge();

            Person tom = new(37);
            tom.CheckAge();

            Console.WriteLine(Person.retirementAge);
            Person.retirementAge = 67;*/

            /*Console.Write("Ведите количество карт для выбора: ");
            string? line = Console.ReadLine();
            if (int.TryParse(line, out int num)) {
                foreach (string card in CardPicker.PickRandomCards(num)) {
                    Console.WriteLine(card);
                }
            }
            else {
                Console.WriteLine("Введите корректное число");
            }*/

            // Самостоятельные задания

            // Задание 1: Класс «Книга»

            Book book = new();

            Book book1 = new("Война и мир", "Толстой", 1869, true);

            book.PrintInfo();
            book1.PrintInfo();

            // Задание 2: Класс «Банковский счёт»

            BankAccount account = new("123", 0);

            account.PrintBalance();

            account.Deposit(1000);

            account.Withdraw(500);

            account.PrintBalance();

            // Задание 3: Класс «Автомобиль»

            Car car = new("Tesla Model S", 240);
            car.Accelerate(120);
            car.PrintInfo();
            car.Brake();

            // Задание 4: Класс «Игральный кубик»

            Dice dice6 = new();
            Dice dice12 = new(12);

            Console.Write($"{dice6.PrintInfo()}: ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(dice6.Roll());
                if (i < 2) Console.Write(", ");
            }

            Console.WriteLine("\n");

            Console.Write($"{dice12.PrintInfo()}: ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(dice12.Roll());
                if (i < 2) Console.Write(", ");
            }

            // Задание 5: Создание класса персонажа

            Character warrior = new(200, 50);
            Character mage = new(100, 200);
            Character archer = new(150, 100);


            Console.WriteLine("~~~ Характеристики персонажей ~~~ \n");

            Console.Write("Воин: ");
            warrior.PrintInfo();

            Console.Write("Маг: ");
            mage.PrintInfo();

            Console.Write("Лучник: ");
            archer.PrintInfo();

            Console.WriteLine("\n ~~~ Атаки персонажей ~~~ \n");

            Console.Write("Воин: ");
            warrior.Attack();

            Console.Write("Маг: ");
            mage.Attack();

            Console.Write("Лучник: ");
            archer.Attack();

        }
    }
    /*class Person()
    {
        static public void Print()
        {
            Console.WriteLine("Hello");
        }
    }*/
}