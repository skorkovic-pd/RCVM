using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace RedCross.Application.Data.RepositoryInterfaces;

public interface IVolunteerRepository : IRepository<Volunteer>
{
    Task<List<Volunteer>> GetAllWithPagination(int pageIndex, int pageSize);
    Task<Volunteer> GetByIdAsync(VolunteerId id);
    Task DeleteAsync(VolunteerId volunteerId);
}