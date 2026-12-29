public class RobotVacuum :Appliance
{
    public int BatteryLevel { get; }

    public RobotVacuum(string brand, string room, int batteryLevel) : base(brand, room)
    {
        BatteryLevel = batteryLevel;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, battery level: {BatteryLevel} %";
    }

    public override void TurnOn()
    {
        base.TurnOn();
        Console.WriteLine($"Robot vacuum \"{Brand}\" has started cleaning.");
    }

    public override double GetDailyEnergyUsage()
    {
        return 0.4;
    }

    public void PrintCleaningEnergy()
    {
        Console.WriteLine($"Robot vacuum \"{Brand}\" energy consumption (last 24h): 0.4 kWh");
    }
}