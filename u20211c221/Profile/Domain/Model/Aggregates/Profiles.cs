using u20211c221.IAM.Domain.Model.Aggregates;

namespace u20211c221.Profile.Domain.Model.Aggregates;

public partial class Profiles
{
    public int Id { get; }
    
    public int UserId { get; set; } // FK y UNIQUE
    
    public User User { get; private set; } 
    public string Name { get; private set; }
    public string Role { get; private set; }

    protected Profiles()
    {
        Name = string.Empty;
        Role = string.Empty;
    }
    
    public Profiles(int userId, string name, string role)
    {
        UserId = userId;
        Name = name;
        Role = role;
    }
    
    public void Update(int userId, string name)
    {
        UserId = userId;
        Name = name;
    }
}