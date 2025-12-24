using RedCross.Application.Data.RepositoryInterfaces;
using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace RedCross.Infrastructure.Data.Repository;

public class VolunteerRepository : Repository<Volunteer>, IVolunteerRepository
{
    public VolunteerRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    public async Task<List<Volunteer>> GetAllWithPagination(int pageIndex, int pageSize)
        => await _dbContext.Volunteers
            .OrderBy(v => v.PersonalData.FirstName)
            .Skip(pageSize * pageIndex)
            .Take(pageSize)
            .ToListAsync(); 
    
    
    public async Task<Volunteer> GetByIdAsync(VolunteerId id)
    {
        return await _dbContext.Set<Volunteer>().FindAsync(id);
    }

    public async Task DeleteAsync(VolunteerId volunteerId)
    {
        var entity = await GetByIdAsync(volunteerId);
        if (entity != null)
        {
            _dbContext.Set<Volunteer>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}