using AutoMapper;
using AutoMapper.QueryableExtensions;
using IndemnitySystem.Application.Common.Models;
using IndemnitySystem.Application.Features.RegistryEntries.Dtos;
using IndemnitySystem.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace IndemnitySystem.Application.Features.RegistryEntries.Queries;

public class GetRegistryEntriesQueryHandler : IRequestHandler<GetRegistryEntriesQuery, PaginatedList<RegistryEntryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetRegistryEntriesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<RegistryEntryDto>> Handle(GetRegistryEntriesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.RegistryEntries
            .AsNoTracking();

        if (!string.IsNullOrEmpty(request.StatusFilter))
        {
            query = query.Where(re => re.Status == request.StatusFilter);
        }

        var projectedQuery = query.ProjectTo<RegistryEntryDto>(_mapper.ConfigurationProvider)
                                  .OrderByDescending(t => t.EntryDate);

        return await PaginatedList<RegistryEntryDto>.CreateAsync(projectedQuery, request.PageNumber, request.PageSize);
    }
}
