namespace RedCross.Domain.Models;

public class Volunteer : Aggregate<VolunteerId>
{
    public PersonalData PersonalData { get; private set; } = default!;

    public static Volunteer Create(VolunteerId id, PersonalData personalData)
    {
        var volunteer = new Volunteer
        {
            Id = id,
            PersonalData = personalData
        };
        
        volunteer.AddDomainEvent(new VolunteerCreatedEvent(volunteer));
        return volunteer;
    }
    
    public void Update(PersonalData personalData)
    {
        PersonalData = personalData;   
        
        // AddDomainEvent(new OrderUpdatedEvent(this));
    }
}