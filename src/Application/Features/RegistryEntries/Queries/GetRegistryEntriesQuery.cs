using IndemnitySystem.Application.Common.Models;
using IndemnitySystem.Application.Features.RegistryEntries.Dtos;
using MediatR;

namespace IndemnitySystem.Application.Features.RegistryEntries.Queries;

public class GetRegistryEntriesQuery : IRequest<PaginatedList<RegistryEntryDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? StatusFilter { get; set; }
}
