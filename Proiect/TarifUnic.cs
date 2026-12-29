using System;

namespace Proiect;

public class TarifUnic : PlanTarif
{
    public TarifUnic(double pret) : base(pret)
    {
    }

     //TO DO: de modificat metodele de calculare ale costului total, inca ma gandesc cum

    /*public override RezultatCalcul CalculeazaCost(double consum)
    {
        EstePozitiv(consum);
        //return new RezultatCalcul(PretBaza*consum);
    }*/
}