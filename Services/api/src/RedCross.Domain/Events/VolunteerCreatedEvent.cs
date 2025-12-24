namespace RedCross.Domain.Events;

public record VolunteerCreatedEvent(Volunteer Volunteer) : IDomainEvent;