class Car
{
    public string model;
    public int speed;
    public int maxSpeed;

    public Car(string model, int maxSpeed)
    {
        this.model = model;
        this.maxSpeed = maxSpeed;
        speed = 0;
    }

    public void Accelerate(int delta)
    {
        if (delta > 0)
        {
            speed += delta;

            if (speed > maxSpeed)
            {
                speed = maxSpeed;
                Console.WriteLine($"Достигнута максимальная скорость: {maxSpeed} км/ч");

            }
            else
            {
                Console.WriteLine($"Скорость увеличена до: {speed} км/ч");
            }
        }
        else
        {
            Console.WriteLine("Приращение скорости должно быть положительным");
        }
    }

    public void Brake()
    {
        speed = 0;
        Console.WriteLine($"После торможения: {speed}");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Модель: {model}, Текушая скорость: {speed} км/ч");
    }
}