using Application.IntegrationTests.Fixtures;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RedCross.Application.Common.Interfaces.Services;
using RedCross.Application.Data.RepositoryInterfaces;
using RedCross.Application.Dtos;
using RedCross.Application.Exceptions.CustomExceptions;
using RedCross.Domain.Exceptions;
using RedCross.Domain.ValueObjects;

namespace Application.IntegrationTests;

public class VolunteerCrudTests(DatabaseFixture fixture) : IClassFixture<DatabaseFixture>
{
    private DatabaseFixture Fixture { get; } = fixture;


    [Fact]
    public async Task GetVolunteersWithPagination_OrdersExist_ReturnedListHasCorrectCount()
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();

        var volunteers = await volunteerService.GetVolunteersWithPagination(0, 2);

        volunteers.Should().HaveCount(2);
    }
    
    [Fact]
    public async Task GetVolunteerById_VolunteerExists_ReturnValueIsNotNull()
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();

        var volunteer = await volunteerService.GetVolunteerById(VolunteerId.Of(new Guid("58c49479-ec65-4de2-86e7-033c546291aa")));

        volunteer.Should().NotBeNull();
    }
    
    [Fact]
    public async Task GetVolunteerById_VolunteerNotExists_ReturnValueIsNull()
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();

        var volunteer = await volunteerService.GetVolunteerById(VolunteerId.Of(new Guid("58c49479-ec65-4de2-86e7-033c54629111")));

        volunteer.Should().BeNull();
    }
    
    [Theory]
    [InlineData("eebc88db-6e3a-4e36-bb9d-8abe525eca66", "Ognjen", "Vidic", Gender.Male, "0101996790011", "ogi@gmail.com")]
    public async Task CreateNewVolunteer_PassedDataIsCorrect_VolunteerIsCreated(string guid, string firstName, string lastName, Gender gender, string jmbg, string email)
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();
        var volunteerRepository = scopedServices.GetRequiredService<IVolunteerRepository>();

        var previousNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();
        
        var volunteerId = await volunteerService.CreateVolunteer(new VolunteerDto
        (
            new Guid(guid),
            new PersonalDataDto(firstName, lastName, gender, jmbg, email)
         )   
        );
        
        volunteerId.Should().NotBeNull();

        var newNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();

        var volunteer = await volunteerRepository.GetByIdAsync(volunteerId);
        volunteer.Should().NotBeNull();
        volunteer.PersonalData.FirstName.Should().Be(firstName);
        volunteer.PersonalData.LastName.Should().Be(lastName);
        volunteer.PersonalData.Gender.Should().Be(gender);
        volunteer.PersonalData.Jmbg.Should().Be(jmbg);
        volunteer.PersonalData.Email.Should().Be(email);
        
        newNumberOfVolunteers.Should().Be(previousNumberOfVolunteers + 1);
    }
    
    [Theory]
    [InlineData("eebc88db-6e3a-4e36-bb9d-8abe525eca66", "Ognjen", "Vidic", Gender.Male, "0101996790011", "ogi@gmail.com")]
    public async Task CreateNewVolunteer_PassedWithEmptyLastName_VolunteerIsNotCreated(string guid, string firstName, string lastName, Gender gender, string jmbg, string email)
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();

        var previousNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();

        var newVolunteerData = new VolunteerDto
        (
            new Guid(guid),
            new PersonalDataDto(firstName, lastName, gender, jmbg, email)
        );
        
        Func<Task> createAction = async () => await volunteerService.CreateVolunteer(newVolunteerData);
        await createAction.Should().ThrowAsync<ArgumentException>();

        var newNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();
        
        newNumberOfVolunteers.Should().Be(previousNumberOfVolunteers);
    }
    
    [Theory]
    [InlineData("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914", "Aleksandar", "Sevrt", Gender.Male, "1111111111111", "acosevrt@gmail.com")]
    public async Task UpdateVolunteer_PassedDataIsCorrect_VolunteerIsUpdated(string guid, string firstName, string lastName, Gender gender, string jmbg, string email)
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();
        var volunteerRepository = scopedServices.GetRequiredService<IVolunteerRepository>();

        var updatedVolunteerData = new VolunteerDto
        (
            new Guid(guid),
            new PersonalDataDto(firstName, lastName, gender, jmbg, email)
        );
        
        await volunteerService.UpdateVolunteer(updatedVolunteerData);

        var updatedVolunteer = await volunteerRepository.GetByIdAsync(VolunteerId.Of(new Guid(guid)));
        
        updatedVolunteer.Should().NotBeNull();
        updatedVolunteer.PersonalData.Jmbg.Should().Be("1111111111111");
        updatedVolunteer.PersonalData.Email.Should().Be("acosevrt@gmail.com");
    }

    [Theory]
    [InlineData("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914", "", "Sevrt", Gender.Male, "1111111111111", "acosevrt@gmail.com")]
    public async Task UpdateVolunteer_PassedDataHasEmptyFirstName_VolunteerIsNotUpdated(string guid, string firstName, string lastName, Gender gender, string jmbg, string email)
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();
        var volunteerRepository = scopedServices.GetRequiredService<IVolunteerRepository>();

        var updatedVolunteerData = new VolunteerDto
        (
            new Guid(guid),
            new PersonalDataDto(firstName, lastName, gender, jmbg, email)
        );
        
        Func<Task> updateAction = async () => await volunteerService.UpdateVolunteer(updatedVolunteerData);
        await updateAction.Should().ThrowAsync<ArgumentException>();

        var updatedVolunteer = await volunteerRepository.GetByIdAsync(VolunteerId.Of(new Guid(guid)));
        
        updatedVolunteer.Should().NotBeNull();
        updatedVolunteer.PersonalData.FirstName.Should().Be("Aleksandar");
    }
    
    [Theory]
    [InlineData("4f136e9f-ff8c-4c1f-9a33-d12f689bdab8")]
    public async Task DeleteVolunteer_PassedCorrectId_VolunteerIsDeleted(string guid)
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();
        var volunteerRepository = scopedServices.GetRequiredService<IVolunteerRepository>();
        
        var previousNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();
        
        await volunteerService.DeleteVolunteer(VolunteerId.Of(new Guid(guid)));

        var deletedVolunteer = await volunteerRepository.GetByIdAsync(VolunteerId.Of(new Guid(guid)));
        var newNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();
        
        deletedVolunteer.Should().BeNull();
        newNumberOfVolunteers.Should().Be(previousNumberOfVolunteers - 1);
    }
    
    [Theory]
    [InlineData("4f136e9f-ff8c-4c1f-9a33-d12f689bdbbb")]
    public async Task DeleteVolunteer_PassedNonExistingId_NumberOfVolunteersIsNotChanged(string guid)
    {
        using var scope = Fixture.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        
        var volunteerService = scopedServices.GetRequiredService<IVolunteerService>();

        var previousNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();
        
        Func<Task> deleteAction = async () => await volunteerService.DeleteVolunteer(VolunteerId.Of(new Guid(guid)));
        await deleteAction.Should().ThrowAsync<VolunteerNotFoundException>();

        var newNumberOfVolunteers = await volunteerService.GetTotalVolunteersCount();
        newNumberOfVolunteers.Should().Be(previousNumberOfVolunteers);
    }
}