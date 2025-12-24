using RedCross.Application.Common.Interfaces.Services;

namespace RedCross.Application.CQRSHandlers.Volunteers.Commands.CreateVolunteer;

public class CreateVolunteerHandler
    (IVolunteerService volunteerService)
    : ICommandHandler<CreateVolunteerCommand, CreateVolunteerResult>
{
    public async Task<CreateVolunteerResult> Handle(CreateVolunteerCommand command, CancellationToken cancellationToken)
    {
        var volunteerId = await volunteerService.CreateVolunteer(command.Volunteer);
        
        return new CreateVolunteerResult(volunteerId.Value);
    }

}