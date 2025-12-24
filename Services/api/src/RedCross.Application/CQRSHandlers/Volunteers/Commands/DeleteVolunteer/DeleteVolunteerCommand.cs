namespace RedCross.Application.CQRSHandlers.Volunteers.Commands.DeleteVolunteer;

public record DeleteVolunteerCommand(Guid VolunteerId)
    : ICommand<DeleteVolunteerResult>;
    
public record DeleteVolunteerResult(bool IsSuccess);

public class DeleteVolunteerCommandValidator : AbstractValidator<DeleteVolunteerCommand>
{
    public DeleteVolunteerCommandValidator()
    {
        RuleFor(x => x.VolunteerId).NotEmpty().WithMessage("VolunteerId is required");
    }
}