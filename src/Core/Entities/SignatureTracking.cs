using System;

namespace IndemnitySystem.Core.Entities;

public class SignatureTracking
{
    public int Id { get; set; }

    public int RegistryEntryId { get; set; }
    public RegistryEntry RegistryEntry { get; set; }

    public string SignatoryName { get; set; }
    public DateTime? SignatureDate { get; set; }
    public string Status { get; set; } // 'في الانتظار', 'موقع', 'مرفوض'
    public string Notes { get; set; }
}
