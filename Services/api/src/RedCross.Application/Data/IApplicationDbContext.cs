using Microsoft.EntityFrameworkCore;
using RedCross.Domain.Models;

namespace RedCross.Application.Data;

public interface IApplicationDbContext
{
    DbSet<Volunteer> Volunteers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}