public class Refrigerator
{
    public string Brand { get; }
    public int Temperature { get; }

    public Refrigerator(string brand, int temperature)
    {
        Brand = brand;
        Temperature = temperature;
    }

    public void StartCooling()
    {
        Console.WriteLine($"Refrigerator \"{Brand}\" has started cooling.");
    }

    public void StopCooling()
    {
        Console.WriteLine($"Refrigerator \"{Brand}\" has stopped cooling.");
    }

    public void PrintCoolingEnergy()
    {
        Console.WriteLine($"Refrigerator \"{Brand}\" energy consumption (last 24h): 3.6 kWh");
    }
}