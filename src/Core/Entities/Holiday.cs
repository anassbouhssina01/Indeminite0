using System;

namespace IndemnitySystem.Core.Entities;

public class Holiday
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Name { get; set; }
    public string Country { get; set; } // In case the system expands
}
