public class JizdniKolo : DopravniProstredek
{
    private const decimal CenaZaHodinu = 50m;

    public JizdniKolo(string nazev) : base(nazev)
    {
    }

    public override decimal SpocitejCenu(int pocetHodin)
    {
        if (pocetHodin <= 0)
        {
            return 0m;
        }

        return pocetHodin * CenaZaHodinu;
    }
}