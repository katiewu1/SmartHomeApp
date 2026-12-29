public class Oven : Appliance
{
    public int MaxTemperature { get; }

    public Oven(string brand, string room, int maxTemperature) : base(brand, room)
    {
        MaxTemperature = maxTemperature;
    }

    public override void TurnOn()
    {
        base.TurnOn();
        Console.WriteLine($"Oven \"{Brand}\" has started heating.");
    }

    public override void TurnOff()
    {
        base.TurnOff();
        Console.WriteLine($"Oven \"{Brand}\" has stopped heating.");
    }

    public override double GetDailyEnergyUsage()
    {
        return 2.5;
    }

    public void PrintHeatingEnergy()
    {
        Console.WriteLine($"Oven \"{Brand}\" energy consumption (last 24h): 2.5 kWh");
    }
}