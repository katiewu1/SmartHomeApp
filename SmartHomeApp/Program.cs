List<object> devices = new List<object>();

// TODO: Skapa en av varje apparat och lägg dem i devices.

devices.Add(new Washer("LG", "Laundry room", 8));
devices.Add(new Refrigerator("samsung","Kitchen", 4));
devices.Add(new Oven("electrolux","Kitchen", 250));
devices.Add(new RobotVacuum("xiaomi","Hallway", 80));
devices.Add(new CoffeeMachine("moccamaster","Kitchen", 6));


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
            washer.TurnOn();
            washer.TurnOff();
        }
        else if (device is Refrigerator)
        {
            Refrigerator refrigerator = (Refrigerator)device;

            refrigerator.TurnOn();
            refrigerator.TurnOff();
        }
        else if (device is Oven)
        {
            Oven oven = (Oven)device;

            oven.TurnOn();
            oven.TurnOff();
        }
        else if (device is RobotVacuum)
        {
            RobotVacuum robotVacuum = (RobotVacuum)device;

            robotVacuum.TurnOn();
            robotVacuum.TurnOff();
        }
        else if (device is CoffeeMachine coffeeMachine)
        {
            coffeeMachine.TurnOn();
            coffeeMachine.TurnOff();
        }
    }
}
static void ReportAllEnergy(List<object> devices)
{
    foreach (object device in devices)
    {
        // TODO: Kontrollera typen och casta.
        // Anropa rätt metod för att skriva ut energiförbrukningen.

        // Pattern matching: Om typkontrollen lyckas får man en variabel av typen "Washer" som refererar till samma objekt som "device".
        // "Washer" är typen man testar mot.
        // "washer" är namnet på en ny variabel. 

        if (device is Washer washer) 
        {                             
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
        else if (device is CoffeeMachine coffeeMachine)
        {
            coffeeMachine.PrintBrewingEnergy();
        }
    }
}

