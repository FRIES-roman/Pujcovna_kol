public abstract class DopravniProstredek : IVypujcitelne, IOcenitelne
{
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