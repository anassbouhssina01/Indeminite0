namespace IndemnitySystem.Core.Entities;

public class Affiliation
{
    public int Id { get; set; }
    public string Label { get; set; } // نظامي، ملحق، مؤسسة X...
    public bool IsInternal { get; set; } // 1 = داخلي، 0 = خارجي
}
