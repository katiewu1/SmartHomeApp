public class Refrigerator : Appliance
{
    public int Temperature { get; }

    public Refrigerator(string brand, string room, int temperature) : base(brand, room)
    {
        Temperature = temperature;
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, temperature: {Temperature} °C";
    }

    public override void TurnOn()
    {
        base.TurnOn();
        Console.WriteLine($"Refrigerator \"{Brand}\" has started cooling.");
    }

    public override double GetDailyEnergyUsage()
    {
        return 3.6;
    }
}