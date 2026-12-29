public class CoffeeMachine
{
    public string Brand { get; }
    public int CupsPerBrew { get; }

    public CoffeeMachine(string brand, int cupsPerBrew)
    {
        Brand = brand;
        CupsPerBrew = cupsPerBrew;
    }

    public void TurnOn()
    {
        Console.WriteLine($"Coffee machine \"{Brand}\" has started brewing.");
    }

    public void TurnOff()
    {
        Console.WriteLine($"Coffee machine \"{Brand}\" has stopped brewing.");
    }

    public void PrintBrewingEnergy()
    {
        Console.WriteLine($"Coffee machine \"{Brand}\" energy consumption (last 24h): 0.3 kWh");
    }
}