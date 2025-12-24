namespace RedCross.Application.Exceptions.CustomExceptions;

public class VolunteerNotFoundException : NotFoundException
{
    public VolunteerNotFoundException(Guid id) : base("Volunteer", id)
    {
    }
}