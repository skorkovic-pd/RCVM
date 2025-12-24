using RedCross.Application.Common.Interfaces.Services;

namespace RedCross.Application.CQRSHandlers.Volunteers.Commands.UpdateVolunteer;

public class UpdateVolunteerHandler
    (IVolunteerService volunteerService)
    : ICommandHandler<UpdateVolunteerCommand, UpdateVolunteerResult>
{
    public async Task<UpdateVolunteerResult> Handle(UpdateVolunteerCommand command, CancellationToken cancellationToken)
    {
        await volunteerService.UpdateVolunteer(command.Volunteer);

        return new UpdateVolunteerResult(true);
    }
}