namespace RedCross.Application.CQRSHandlers.Volunteers.Commands.CreateVolunteer;

public record CreateVolunteerCommand(VolunteerDto Volunteer)
    : ICommand<CreateVolunteerResult>;
    
public record CreateVolunteerResult(Guid VolunteerId);

public class CreateVolunteerCommandValidator : AbstractValidator<CreateVolunteerCommand>
{
    public CreateVolunteerCommandValidator()
    {
        RuleFor(x => x.Volunteer.PersonalData.FirstName).NotEmpty().WithMessage("First name is required");
        RuleFor(x => x.Volunteer.PersonalData.LastName).NotEmpty().WithMessage("Last name is required");
    }
}