namespace RedCross.Domain.ValueObjects;

public record PersonalData
{
    public string FirstName { get; } = default!;
    public string LastName { get; } = default!;
    public Gender Gender { get; } = Gender.Male;
    public string? Jmbg { get; } = default!;
    public string? Email { get; } = default!;
    
    protected PersonalData() { }

    private PersonalData(string firstName, string lastName, Gender gender, string jmbg, string email)
    {
        FirstName = firstName;
        LastName = lastName;
        Gender = gender;
        Jmbg = jmbg;
        Email = email;
    }

    public static PersonalData Of(string firstName, string lastName, Gender gender, string? jmbg, string? email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        return new PersonalData(firstName, lastName, gender, jmbg, email);
    }
}

public enum Gender
{
    Male = 0,
    Female = 1
}