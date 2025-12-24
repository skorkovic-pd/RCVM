using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace RedCross.Infrastructure.Data.Extensions;

public class InitialData
{
    public static IEnumerable<Volunteer> Volunteers
    {
        get
        {
            var personalDataVolunteer1 = PersonalData.Of("Danilo", "Starcevic", Gender.Male, "0101996790011", "danilo@gmail.com");
            var personalDataVolunteer2 = PersonalData.Of("Aleksandar", "Sevrt", Gender.Male, "0340559910351", "aco@gmail.com");
            var personalDataVolunteer3 = PersonalData.Of("Masa", "Corbic", Gender.Female, "0606996331934", "masa@gmail.com");
            
            return new List<Volunteer>
            {
                Volunteer.Create(VolunteerId.Of(new Guid("58c49479-ec65-4de2-86e7-033c546291aa")), personalDataVolunteer1),
                Volunteer.Create(VolunteerId.Of(new Guid("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914")), personalDataVolunteer2),
                Volunteer.Create(VolunteerId.Of(new Guid("4f136e9f-ff8c-4c1f-9a33-d12f689bdab8")), personalDataVolunteer3),
            };
        }
    }
        
}