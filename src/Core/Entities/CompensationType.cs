namespace IndemnitySystem.Core.Entities;

public class CompensationType
{
    public int Id { get; set; }
    public string Code { get; set; } // e.g., TRAVEL_LOCAL, MISSION, TRAVEL_FOREIGN
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
}
