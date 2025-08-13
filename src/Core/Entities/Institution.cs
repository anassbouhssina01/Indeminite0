namespace IndemnitySystem.Core.Entities;

public class Institution
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; } // "قضائية"، "أمنية"، "مؤسسة خارجية"...
    public bool IsInternal { get; set; }
}
