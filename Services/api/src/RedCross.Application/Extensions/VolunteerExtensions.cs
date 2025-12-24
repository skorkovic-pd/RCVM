using RedCross.Domain.Models;

namespace RedCross.Application.Extensions;

public static class VolunteerExtensions
{
    public static IEnumerable<VolunteerDto> ToVolunteerDtoList(this IEnumerable<Volunteer> volunteers)
    {
        return volunteers.Select(volunteer => new VolunteerDto(
            Id: volunteer.Id.Value,
            PersonalData: new PersonalDataDto(volunteer.PersonalData.FirstName, volunteer.PersonalData.LastName,
                volunteer.PersonalData.Gender, volunteer.PersonalData.Jmbg, volunteer.PersonalData.Email)
        ));
    }

    public static VolunteerDto ToVolunteerDto(this Volunteer volunteer)
    {
        return new VolunteerDto(
            Id: volunteer.Id.Value,
            PersonalData: new PersonalDataDto(volunteer.PersonalData.FirstName, volunteer.PersonalData.LastName,
                volunteer.PersonalData.Gender, volunteer.PersonalData.Jmbg, volunteer.PersonalData.Email));
    }
}