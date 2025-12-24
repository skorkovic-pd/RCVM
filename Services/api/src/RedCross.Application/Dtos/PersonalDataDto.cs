using RedCross.Domain.ValueObjects;

namespace RedCross.Application.Dtos;

public record PersonalDataDto(string FirstName, string LastName, Gender Gender, string? Jmbg, string? Email);
