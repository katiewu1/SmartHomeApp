public class RobotVacuum
{
    public string Brand { get; }
    public int BatteryLevel { get; }

    public RobotVacuum(string brand, int batteryLevel)
    {
        Brand = brand;
        BatteryLevel = batteryLevel;
    }

    public void StartCleaning()
    {
        Console.WriteLine($"RobotVacuum \"{Brand}\" has started cleaning.");
    }

    public void StopCleaning()
    {
        Console.WriteLine($"RobotVacuum \"{Brand}\" has stopped cleaning.");
    }

    public void PrintCleaningEnergy()
    {
        Console.WriteLine($"RobotVacuum \"{Brand}\" energy consumption (last 24h): 0.4 kWh");
    }
}