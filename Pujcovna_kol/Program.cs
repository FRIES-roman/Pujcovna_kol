using System;

public interface IVypujcitelne
{
    bool Vypujcit();
    bool Vratit();
}

public interface IOcenitelne
{
    decimal SpocitejCenu(int pocetHodin);
}

public abstract class DopravniProstredek : IVypujcitelne, IOcenitelne
{
    public string Nazev { get; }
    public bool JeVypujceny { get; private set; }

    protected DopravniProstredek(string nazev)
    {
        Nazev = nazev;
        JeVypujceny = false;
    }

    public virtual bool Vypujcit()
    {
        if (JeVypujceny)
            return false;

        JeVypujceny = true;
        return true;
    }

    public bool Vratit()
    {
        if (!JeVypujceny)
            return false;

        JeVypujceny = false;
        return true;
    }

    public abstract decimal SpocitejCenu(int pocetHodin);
}

public class JizdniKolo : DopravniProstredek
{
    public JizdniKolo(string nazev) : base(nazev)
    {
    }

    public override decimal SpocitejCenu(int pocetHodin)
    {
        if (pocetHodin <= 0)
            return 0m;

        return pocetHodin * 50m;
    }
}

public class Elektrokolo : JizdniKolo
{
    public int NabitiBaterie { get; private set; }

    public Elektrokolo(string nazev, int nabitiBaterie) : base(nazev)
    {
        if (nabitiBaterie < 0 || nabitiBaterie > 100)
            throw new ArgumentOutOfRangeException(nameof(nabitiBaterie), "Nabití baterie musí být v rozsahu 0 až 100 %.");

        NabitiBaterie = nabitiBaterie;
    }

    public override bool Vypujcit()
    {
        if (NabitiBaterie < 20)
            return false;

        return base.Vypujcit();
    }

    public override decimal SpocitejCenu(int pocetHodin)
    {
        decimal zakladniCena = base.SpocitejCenu(pocetHodin);
        if (zakladniCena == 0m)
            return 0m;

        return zakladniCena + 80m;
    }

    public bool Dobij(int procentniBody)
    {
        if (procentniBody <= 0 || JeVypujceny || NabitiBaterie + procentniBody > 100)
            return false;

        NabitiBaterie += procentniBody;
        return true;
    }
}

