using RedCross.Application.Common.Interfaces.Services;
using RedCross.Application.Data.RepositoryInterfaces;
using RedCross.Application.Exceptions.CustomExceptions;
using RedCross.Domain.ValueObjects;

namespace RedCross.Application.CQRSHandlers.Volunteers.Commands.DeleteVolunteer;

public class DeleteVolunteerHandler(IVolunteerService volunteerService)
    : ICommandHandler<DeleteVolunteerCommand, DeleteVolunteerResult>
{
    public async Task<DeleteVolunteerResult> Handle(DeleteVolunteerCommand command, CancellationToken cancellationToken)
    {

        return new DeleteVolunteerResult(true);        
    }
}