public class Washer : Appliance
{
    public int CapacityKg { get; }

    public Washer(string brand, string room, int capacityKg) : base(brand, room)
    {
        CapacityKg = capacityKg;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
    }

    public override void TurnOn()
    {
        base.TurnOn();
        Console.WriteLine($"Washer \"{Brand}\" has started washing.");
    }

    public override double GetDailyEnergyUsage()
    {
        return 1.2;
    }

    public void PrintWashEnergy()
    {
        Console.WriteLine($"Washer \"{Brand}\" energy consumption (last 24h): 1.2 kWh");
    }
}