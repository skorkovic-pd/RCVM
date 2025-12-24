using RedCross.Domain.Exceptions;

namespace RedCross.Domain.ValueObjects;

public class VolunteerId
{
    public Guid Value { get; }
    private VolunteerId(Guid value) => Value = value;

    public static VolunteerId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value == Guid.Empty)
        {
            throw new DomainException("VolunteerId cannot be empty");
        }
        
        return new VolunteerId(value);
    }
}