public class Oven
{
    public string Brand { get; }
    public int MaxTemperature { get; }

    public Oven(string brand, int maxTemperature)
    {
        Brand = brand;
        MaxTemperature = maxTemperature;
    }

    public void StartHeating()
    {
        Console.WriteLine($"Oven \"{Brand}\" has started heating.");
    }

    public void StopHeating()
    {
        Console.WriteLine($"Oven \"{Brand}\" has stopped heating.");
    }

    public void PrintHeatingEnergy()
    {
        Console.WriteLine($"Oven \"{Brand}\" energy consumption (last 24h): 2.5 kWh");
    }
}