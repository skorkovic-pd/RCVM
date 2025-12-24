using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace RedCross.Infrastructure.Data.Configurations;

public class VolunteerConfiguration : IEntityTypeConfiguration<Volunteer>
{
    public void Configure(EntityTypeBuilder<Volunteer> builder)
    {
        builder.HasKey(v => v.Id);
        
        builder.Property(v => v.Id).HasConversion(
            volunteerId => volunteerId.Value,
            dbId => VolunteerId.Of(dbId));

        builder.ComplexProperty(
            v => v.PersonalData, personalDataBuilder =>
            {
                personalDataBuilder.Property(v => v.FirstName)
                    .HasMaxLength(30)
                    .IsRequired();
                
                personalDataBuilder.Property(v => v.LastName)
                    .HasMaxLength(40)
                    .IsRequired();

                personalDataBuilder.Property(v => v.Email)
                    .HasMaxLength(50);
                
                personalDataBuilder.Property(v => v.Jmbg)
                    .HasMaxLength(13);
            });
    }
}