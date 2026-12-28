List<object> devices = new List<object>();

// TODO: Skapa en av varje apparat och lägg dem i devices.
devices.Add(new Washer("LG", 8));
devices.Add(new Refrigerator("Samsung", 4));
devices.Add(new Oven("Electrolux", 250));
devices.Add(new RobotVacuum("Xiaomi", 80));


RunMorningRoutine(devices);
Console.WriteLine();
ReportAllEnergy(devices);

static void RunMorningRoutine(List<object> devices)
{
    foreach (object device in devices)
    {
        // TODO: Kontrollera typen med is.
        // Casta till rätt typ och anropa start- och stoppmetoden.

        if (device is Washer) // Typkontroll. Variabeln device har fortfarande typen object
        {
            Washer washer = (Washer)device; // (Washer)device: explicit cast (unsafe cast). Referensen till objektet får här typen Washer
                                            // Washer washer: sparar referensen i variabeln "washer", går nu att anropa washers metoder via den
            washer.StartWash();
            washer.StopWash();
        }
        else if (device is Refrigerator)
        {
            Refrigerator refrigerator = (Refrigerator)device;

            refrigerator.StartCooling();
            refrigerator.StopCooling();
        }
        else if (device is Oven)
        {
            Oven oven = (Oven)device;

            oven.StartHeating();
            oven.StartHeating();
        }
        else if (device is RobotVacuum)
        {
            RobotVacuum robotVacuum = (RobotVacuum)device;

            robotVacuum.StartCleaning();
            robotVacuum.StopCleaning();
        }
    }
}
static void ReportAllEnergy(List<object> devices)
{
    foreach (object device in devices)
    {
        // TODO: Kontrollera typen och casta.
        // Anropa rätt metod för att skriva ut energiförbrukningen.

        if (device is Washer) 
        {
            Washer washer = (Washer)device; 
                                            
            washer.PrintWashEnergy();
        }
        else if (device is Refrigerator)
        {
            Refrigerator refrigerator = (Refrigerator)device;

            refrigerator.PrintCoolingEnergy();
        }
        else if (device is Oven)
        {
            Oven oven = (Oven)device;

            oven.PrintHeatingEnergy();
        }
        else if (device is RobotVacuum)
        {
            RobotVacuum robotVacuum = (RobotVacuum)device;

            robotVacuum.PrintCleaningEnergy();
        }
    }
}

