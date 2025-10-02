class Tv{
    private int volume = 100;
    public void SetVolume(int newValue) {
        if (newValue >= 0 && newValue <= 100) {
            volume = newValue;
            Console.WriteLine($"Грмокость - {newValue}");
        }
        else {
            Console.WriteLine("Громкость должна быть в прeделах от 0 до 100");
        }
    }
}
