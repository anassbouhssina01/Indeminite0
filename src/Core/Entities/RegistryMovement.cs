using System;

namespace IndemnitySystem.Core.Entities;

public class RegistryMovement
{
    public int Id { get; set; }

    public int RegistryEntryId { get; set; }
    public RegistryEntry RegistryEntry { get; set; }

    public int FromUnitId { get; set; }
    public OrganizationalUnit FromUnit { get; set; }

    public int ToUnitId { get; set; }
    public OrganizationalUnit ToUnit { get; set; }

    public DateTime SentDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public string Action { get; set; } // 'إرسال', 'استلام', 'توقيع', 'إرجاع'
    public string Notes { get; set; }
}
