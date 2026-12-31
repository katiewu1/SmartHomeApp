public abstract class Appliance // abstract: kan inte längre skapa en instans av den direkt
{
    public string Brand { get; }
    public string Room { get; }
    public bool IsOn { get; protected set; }

    protected Appliance(string brand, string room) // protected: konstruktorn är avsedd att användas vid arv
    {
        // TODO: Spara märke och rum. Apparaten ska vara avstängd.

        Brand = brand;
        Room = room;
        IsOn = false;
    }

    public virtual string GetInfo()
    {
        // TODO: Returnera märke och rum, t.ex. "LG in Laundry room".

        return $"{Brand} in {Room}";
    }

    public virtual void TurnOn()
    {
        // TODO: Sätt IsOn till true.

        IsOn = true;
    }

    public virtual void TurnOff()
    {
        // TODO: Sätt IsOn till false.

        IsOn = false;
    }

    //public virtual double GetDailyEnergyUsage()
    //{
    //    // TODO: Returnera 0 tills vidare.

    //    return 0;
    //}

    public abstract double GetDailyEnergyUsage();
}

