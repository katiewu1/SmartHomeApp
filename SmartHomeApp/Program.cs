List<Appliance> devices = new List<Appliance>();

// TODO: Skapa en av varje apparat och lägg dem i devices.

devices.Add(new Washer("LG", "Laundry room", 8));
devices.Add(new Refrigerator("samsung","Kitchen", 4));
devices.Add(new Oven("electrolux","Kitchen", 250));
devices.Add(new RobotVacuum("xiaomi","Hallway", 80));
devices.Add(new CoffeeMachine("moccamaster","Kitchen", 6));


RunMorningRoutine(devices);
Console.WriteLine();
ReportAllEnergy(devices);

static void RunMorningRoutine(List<Appliance> devices)
{
    foreach (Appliance device in devices)
    {
        // TODO: Kontrollera typen med is.
        // Casta till rätt typ och anropa start- och stoppmetoden.

        device.TurnOn();
        device.TurnOff();
    }
}
static void ReportAllEnergy(List<Appliance> devices)
{
    foreach (Appliance device in devices)
    {
        // TODO: Kontrollera typen och casta.
        // Anropa rätt metod för att skriva ut energiförbrukningen.

        double energyUsage = device.GetDailyEnergyUsage();
        string deviceInfo = device.GetInfo();

        Console.WriteLine($"{deviceInfo}. Energy consumption (last 24h): {energyUsage} kWh");
    }
}

