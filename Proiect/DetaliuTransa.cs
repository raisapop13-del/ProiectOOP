using System;

namespace Proiect;

public class DetaliuTransa
{
    public double CantitateKwh{get; private set;}
    public double PretUnitar{get; private set;}
    public double Cost{get; private set;}
    public DetaliuTransa(double cantitate,double pret, double cost)
    {
        CantitateKwh=cantitate;
        PretUnitar=pret;
        Cost=cost;
    }
}