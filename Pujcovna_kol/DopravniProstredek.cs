public abstract class DopravniProstredek : IVypujcitelne, IOcenitelne
{
    public string Nazev { get; private set; }
    public bool JeVypujceny { get; private set; }

    protected DopravniProstredek(string nazev)
    {
        Nazev = nazev;
        JeVypujceny = false;
    }

    public virtual bool Vypujcit()
    {
        if (JeVypujceny)
        {
            return false;
        }

        JeVypujceny = true;
        return true;
    }

    public bool Vratit()
    {
        if (!JeVypujceny)
        {
            return false;
        }

        JeVypujceny = false;
        return true;
    }

    public abstract decimal SpocitejCenu(int pocetHodin);
}