using System;

namespace Proiect;

public class RezultatCalcul
{
    public double TotalCost{get; private set;}
    public IReadOnlyList<DetaliuTransa> Transe;
    public RezultatCalcul(double total,List<DetaliuTransa> transe)
    {
        TotalCost=total;
        Transe=transe.AsReadOnly();
    }
}