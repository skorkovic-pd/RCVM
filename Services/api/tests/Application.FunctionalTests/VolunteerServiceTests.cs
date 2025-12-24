using FluentAssertions;
using Moq;
using RedCross.Application.Data.RepositoryInterfaces;
using RedCross.Application.Services;
using RedCross.Domain.Models;
using RedCross.Domain.ValueObjects;

namespace Application.FunctionalTests;

public class VolunteerServiceTests
{
    private readonly Mock<IVolunteerRepository> _mockRepository;
    private readonly VolunteerService _service;


    public VolunteerServiceTests()
    {
        _mockRepository = new Mock<IVolunteerRepository>();
        _service = new VolunteerService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetVolunteers_ShouldReturnVolunteers_WhenVolunteersExist()
    {
        var personalDataVolunteer1 = PersonalData.Of("Danilo", "Starcevic", Gender.Male, "0101996790011", "danilo@gmail.com");
        var personalDataVolunteer2 = PersonalData.Of("Aleksandar", "Sevrt", Gender.Male, "0340559910351", "aco@gmail.com");
            
        var volunteer1 = Volunteer.Create(VolunteerId.Of(new Guid("58c49479-ec65-4de2-86e7-033c546291aa")),
            personalDataVolunteer1);
        var volunteer2 =
            Volunteer.Create(VolunteerId.Of(new Guid("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914")), personalDataVolunteer2);

        _mockRepository.Setup(repo => repo
            .GetAllWithPagination(0, 1))
            .ReturnsAsync([
                volunteer1,
                volunteer2
            ]);

        var result = await _service.GetVolunteersWithPagination(0, 1);
        
        result.Should().HaveCount(2);
        
    }
    
    [Fact]
    public async Task GetVolunteers_ShouldNotReturnVolunteers_WhenVolunteersNotExist()
    {
        _mockRepository.Setup(repo => repo
                .GetAllWithPagination(0, 1))
            .ReturnsAsync([]);

        var result = await _service.GetVolunteersWithPagination(0, 1);
        
        result.Should().HaveCount(0);
    }
}