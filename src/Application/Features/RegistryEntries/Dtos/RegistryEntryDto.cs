using System;

namespace IndemnitySystem.Application.Features.RegistryEntries.Dtos;

public class RegistryEntryDto
{
    public int Id { get; set; }
    public string ReferenceCode { get; set; }
    public DateTime EntryDate { get; set; }
    public string Subject { get; set; }
    public string Status { get; set; }
    public int? RelatedCompensationId { get; set; }
}
