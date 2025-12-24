using RedCross.Application.Common.Interfaces.Services;
using RedCross.Application.Extensions;
using RedCross.Domain.ValueObjects;

namespace RedCross.Application.CQRSHandlers.Volunteers.Queries.GetVolunteerById;

public class GetVolunteerByIdHandler(IVolunteerService volunteerService) 
    : IQueryHandler<GetVolunteerByIdQuery, GetVolunteerByIdResult>
{
    public async Task<GetVolunteerByIdResult> Handle(GetVolunteerByIdQuery query, CancellationToken cancellationToken)
    {
        var volunteer = await volunteerService.GetVolunteerById(VolunteerId.Of(query.Id));
        
        return new GetVolunteerByIdResult(volunteer.ToVolunteerDto());
    }
}