using System;

namespace IndemnitySystem.Core.Entities;

public class RegistryEntry
{
    public int Id { get; set; }
    public string ReferenceCode { get; set; }

    public int? RelatedCompensationId { get; set; } // Nullable if the entry is created before compensation details are filled
    public EmployeeCompensation RelatedCompensation { get; set; }

    public DateTime EntryDate { get; set; }
    public string Subject { get; set; }
    public string Notes { get; set; }
    public string Status { get; set; } // 'مسجل', 'معالج', 'مرسل للتوقيع', 'موقع', 'مغلق'

    public ICollection<RegistryMovement> Movements { get; set; } = new List<RegistryMovement>();
    public ICollection<SignatureTracking> Signatures { get; set; } = new List<SignatureTracking>();
}
