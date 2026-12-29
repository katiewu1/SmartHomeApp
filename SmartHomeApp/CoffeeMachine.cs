public class CoffeeMachine : Appliance
{ 
    public int CupsPerBrew { get; }

    public CoffeeMachine(string brand, string room, int cupsPerBrew) : base(brand, room)
    {
        CupsPerBrew = cupsPerBrew;
    }

    public override void TurnOn()
    {
        base.TurnOn();
        Console.WriteLine($"Coffee machine \"{Brand}\" has started brewing.");
    }

    public override void TurnOff()
    {
        base.TurnOff();
        Console.WriteLine($"Coffee machine \"{Brand}\" has stopped brewing.");
    }

    public override double GetDailyEnergyUsage()
    {
        return 0.3;
    }

    public void PrintBrewingEnergy()
    {
        Console.WriteLine($"Coffee machine \"{Brand}\" energy consumption (last 24h): 0.3 kWh");
    }
}