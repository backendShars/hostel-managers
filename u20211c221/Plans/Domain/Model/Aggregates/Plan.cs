using u20211c221.Suscriptions.Domain.Model.Aggregates;

namespace u20211c221.Plans.Domain.Model.Aggregates;

public class Plan
{
    public int Id { get; set; }
    public string Name { get; private set; } 
    public double Cost { get; private set; }
    public string Description { get; private set; }

    public Plan() { }

    public ICollection<Suscription> Suscriptions { get; set; } = new List<Suscription>();
    public Plan(string name, double cost, string description)
    {
        Name = name;
        Cost = cost;
        Description = description;
    }
    
    public void Update(string name, double cost, string description)
    {
        Name = name;
        Cost = cost;
        Description = description;
    }
}