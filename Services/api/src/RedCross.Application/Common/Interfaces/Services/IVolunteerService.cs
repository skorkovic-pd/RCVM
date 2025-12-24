using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace RedCross.Application.Common.Interfaces.Services;

public interface IVolunteerService
{
    Task<List<Volunteer>> GetVolunteersWithPagination(int pageIndex, int pageSize);
    Task<long> GetTotalVolunteersCount();
    Task<Volunteer> GetVolunteerById(VolunteerId id);
    Task<VolunteerId> CreateVolunteer(VolunteerDto volunteerDto);
    Task UpdateVolunteer(VolunteerDto commandVolunteer);
    Task DeleteVolunteer(VolunteerId volunteerId);
}