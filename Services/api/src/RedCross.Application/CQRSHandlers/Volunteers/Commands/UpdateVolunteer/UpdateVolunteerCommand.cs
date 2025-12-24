using RedCross.Application.CQRSHandlers.Volunteers.Commands.CreateVolunteer;

namespace RedCross.Application.CQRSHandlers.Volunteers.Commands.UpdateVolunteer;

public record UpdateVolunteerCommand(VolunteerDto Volunteer)
    : ICommand<UpdateVolunteerResult>;
    
public record UpdateVolunteerResult(bool IsSuccess);

public class UpdateVolunteerCommandValidator : AbstractValidator<UpdateVolunteerCommand>
{
    public UpdateVolunteerCommandValidator()
    {
        RuleFor(x => x.Volunteer.Id).NotEmpty().WithMessage("Id is required");
        RuleFor(x => x.Volunteer.PersonalData.FirstName).NotEmpty().WithMessage("First name is required");
        RuleFor(x => x.Volunteer.PersonalData.LastName).NotEmpty().WithMessage("Last name is required");
    }
       
}