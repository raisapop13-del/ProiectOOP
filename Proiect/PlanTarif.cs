using System;

namespace Proiect;

public abstract class PlanTarif
{
    public double PretBaza {get; private set;}
    public PlanTarif(double pret)
    {
        EstePozitiv(pret);
        PretBaza=pret;
    }
    public abstract RezultatCalcul CalculeazaCost(double consum);

    protected void EstePozitiv(double value)
    {
        if(value<0)
            throw new ArgumentOutOfRangeException("Datele de intrare trebuie sa fie strict pozitive!");
    }
}
