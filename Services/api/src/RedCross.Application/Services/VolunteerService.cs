using RedCross.Application.Common.Interfaces.Services;
using RedCross.Application.Data.RepositoryInterfaces;
using RedCross.Application.Exceptions.CustomExceptions;
using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace RedCross.Application.Services;

internal class VolunteerService
    (IVolunteerRepository volunteerRepository)
    : IVolunteerService
{
    public async Task<List<Volunteer>> GetVolunteersWithPagination(int pageIndex, int pageSize)
    {
        return await volunteerRepository.GetAllWithPagination(pageIndex, pageSize); 
    }

    public async Task<long> GetTotalVolunteersCount()
    {
        return await volunteerRepository.LongCountAsync();
    }

    public async Task<Volunteer> GetVolunteerById(VolunteerId id)
    {
        return await volunteerRepository.GetByIdAsync(id);
    }

    public async Task<VolunteerId> CreateVolunteer(VolunteerDto volunteerDto)
    {
        var volunteer = CreateNewVolunteer(volunteerDto);
        
        await volunteerRepository.AddAsync(volunteer);
        
        return volunteer.Id;
    }

    public async Task UpdateVolunteer(VolunteerDto volunteerDto)
    {
        var volunteerId = VolunteerId.Of(volunteerDto.Id);
        var volunteer = await volunteerRepository.GetByIdAsync(volunteerId);

        if (volunteer is null)
        {
            throw new VolunteerNotFoundException(volunteerDto.Id);
        }

        UpdateVolunteerWithNewValues(volunteer, volunteerDto);
        
        await volunteerRepository.UpdateAsync(volunteer);
    }

    public async Task DeleteVolunteer(VolunteerId volunteerId)
    {
        var volunteer = await volunteerRepository.GetByIdAsync(volunteerId);

        if (volunteer is null)
        {
            throw new VolunteerNotFoundException(volunteerId.Value);
        }

        await volunteerRepository.DeleteAsync(volunteerId);
    }

    private Volunteer CreateNewVolunteer(VolunteerDto volunteer)
    {
        var personalData = PersonalData.Of(
            volunteer.PersonalData.FirstName, 
            volunteer.PersonalData.LastName,
            volunteer.PersonalData.Gender,
            volunteer.PersonalData.Jmbg,
            volunteer.PersonalData.Email);

        var newVolunteer = Volunteer.Create(
            id: VolunteerId.Of(Guid.NewGuid()),
            personalData: personalData);
        
        return newVolunteer;
    }
    
    
    private void UpdateVolunteerWithNewValues(Volunteer volunteer, VolunteerDto volunteerDto)
    {
        var updatedPersonalData = PersonalData.Of(volunteerDto.PersonalData.FirstName,
            volunteerDto.PersonalData.LastName, volunteerDto.PersonalData.Gender, volunteerDto.PersonalData.Jmbg,
            volunteerDto.PersonalData.Email);
        
        volunteer.Update(updatedPersonalData);
    }
}