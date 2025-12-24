using RedCross.Domain.Models;

namespace RedCross.Application.CQRSHandlers.Volunteers.Queries.GetVolunteerById;

public record GetVolunteerByIdQuery(Guid Id)
    : IQuery<GetVolunteerByIdResult>;
    
public record GetVolunteerByIdResult(VolunteerDto Volunteer);