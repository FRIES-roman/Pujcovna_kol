using System;

public class Elektrokolo : JizdniKolo
{
    private const int MinimalniNabitiproVypujcku = 20;
    private const decimal JednorazovyPriplatek = 80m;

    public int NabitiBaterie { get; private set; }

    public Elektrokolo(string nazev, int nabitiBaterie) : base(nazev)
    {
        if (nabitiBaterie < 0 || nabitiBaterie > 100)
        {
         *chybí doplnit validaci  
        }

        NabitiBaterie = nabitiBaterie;
    }

    public override bool Vypujcit()
    {
        if (NabitiBaterie < MinimalniNabitiproVypujcku)
        {
            return false;
        }

        return base.Vypujcit();
    }

    public override decimal SpocitejCenu(int pocetHodin)
    {
        decimal zakladniCena = base.SpocitejCenu(pocetHodin);

        if (zakladniCena <= 0m)
        {
            return 0m;
        }

        return zakladniCena + JednorazovyPriplatek;
    }

    public bool Dobij(int procentniBody)
    {
        if (procentniBody <= 0)
        {
            return false;
        }

        if (JeVypujceny)
        {
            return false;
        }

        if (NabitiBaterie + procentniBody > 100)
        {
            return false;
        }

        NabitiBaterie += procentniBody;
        return true;
    }
}