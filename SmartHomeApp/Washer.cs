public class Washer
{
    public string Brand { get; }
    public int CapacityKg { get; }

    public Washer(string brand, int capacityKg)
    {
        Brand = brand;
        CapacityKg = capacityKg;
    }

    public void StartWash()
    {
        Console.WriteLine($"Washer \"{Brand}\" has started washing.");
    }

    public void StopWash()
    {
        Console.WriteLine($"Washer \"{Brand}\" has stopped washing.");
    }

    public void PrintWashEnergy()
    {
        Console.WriteLine($"Washer \"{Brand}\" energy consumption (last 24h): 1.2 kWh");
    }
}