using RedCross.Application.Common.UtilityClasses;

namespace RedCross.Application.CQRSHandlers.Volunteers.Queries.GetVolunteers;

public record GetVolunteersQuery(PaginationRequest PaginationRequest)
    : IQuery<GetVolunteersResult>;
    
public record GetVolunteersResult(PaginatedResult<VolunteerDto> Volunteers);