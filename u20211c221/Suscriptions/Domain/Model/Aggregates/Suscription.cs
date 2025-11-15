using u20211c221.Plans.Domain.Model.Aggregates;

namespace u20211c221.Suscriptions.Domain.Model.Aggregates;

public class Suscription
{
    public int Id { get;}
    
    public int PlanId { get; private set; } // Clave foránea
    
    public Plan Plan { get; private set; }   // Navegación
    public string NumberCard { get; private set; }
    public string Date { get; private set; }
    public string Cvv { get; private set; }
    
    // Constructor requerido por EF Core (IMPORTANTE)
    public Suscription() {}

    public Suscription(int planId, string numberCard, string date, string cvv)
    {
        PlanId = planId;
        NumberCard = numberCard;
        Date = date;
        Cvv = cvv;
    }
    
    public void Update(int planId, string numberCard, string date, string cvv)
    {
        PlanId = planId;
        NumberCard = numberCard;
        Date = date;
        Cvv = cvv;
    }
}