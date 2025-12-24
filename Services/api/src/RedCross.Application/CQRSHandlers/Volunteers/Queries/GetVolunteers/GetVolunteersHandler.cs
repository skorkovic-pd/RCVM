using RedCross.Application.Common.Interfaces.Services;
using RedCross.Application.Common.UtilityClasses;
using RedCross.Application.Extensions;

namespace RedCross.Application.CQRSHandlers.Volunteers.Queries.GetVolunteers;

public class GetVolunteersHandler(IVolunteerService volunteerService) 
    : IQueryHandler<GetVolunteersQuery, GetVolunteersResult>
{
    public async Task<GetVolunteersResult> Handle(GetVolunteersQuery query, CancellationToken cancellationToken)
    {
        var totalCount = await volunteerService.GetTotalVolunteersCount();
        
        var volunteers = await volunteerService.GetVolunteersWithPagination(
            query.PaginationRequest.PageIndex,
            query.PaginationRequest.PageSize);

        return new GetVolunteersResult(
            new PaginatedResult<VolunteerDto>(
                query.PaginationRequest.PageIndex,
                query.PaginationRequest.PageSize,
                totalCount,
                volunteers.ToVolunteerDtoList()));
    }
}