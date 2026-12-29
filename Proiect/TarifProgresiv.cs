using System;

namespace Proiect;

public class TarifProgresiv : PlanTarif
{
    public double Prag {get; private set;}
    public double PretPestePrag {get; private set;}
    public TarifProgresiv(double pret, double prag,double pret2) : base(pret)
    {
        EstePozitiv(prag);
        Prag=prag;
        EstePozitiv(PretPestePrag);
        PretPestePrag=pret2;
        EsteValid(PretBaza,PretPestePrag);
    }

    //TO DO: de modificat metodele de calculare ale costului total, inca ma gandesc cum

    /*public override RezultatCalcul CalculeazaCost(double consum)
    {
        EstePozitiv(consum);
        if(consum <= Prag)
            return new RezultatCalcul(consum*PretBaza);
        else return new RezultatCalcul(Prag*PretBaza+(consum-Prag)*PretPestePrag);
    }*/
    protected void EsteValid(double value1, double value2)
    {
        if(value2<=value1)
            throw new ArgumentOutOfRangeException("Pretul de prag nu este mai mare ca pretul de baza!");
    }
}
