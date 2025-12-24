using RedCross.Domain.ValueObjects;

namespace RedCross.Application.Dtos;

public record VolunteerDto(
    Guid Id,
    PersonalDataDto PersonalData
    );