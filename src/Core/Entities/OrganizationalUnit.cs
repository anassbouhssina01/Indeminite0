using System.Collections.Generic;

namespace IndemnitySystem.Core.Entities;

public class OrganizationalUnit
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; } // "قطب"، "شعبة"، "TPI - رئاسة"، ...
    public string Role { get; set; } // "رئاسة", "نيابة", "تنظيمية"

    public int? ParentUnitId { get; set; }
    public OrganizationalUnit ParentUnit { get; set; }

    public ICollection<OrganizationalUnit> ChildUnits { get; set; } = new List<OrganizationalUnit>();
}
