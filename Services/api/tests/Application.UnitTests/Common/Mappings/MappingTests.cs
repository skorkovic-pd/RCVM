using System.Runtime.CompilerServices;
using MapsterMapper;
using RedCross.API.Endpoints.Volunteer;
using RedCross.Application.Common.Mapping;
using RedCross.Application.CQRSHandlers.Volunteers.Commands.CreateVolunteer;

namespace Application.UnitTests.Common.Mappings;

public class MappingTests
{
    private readonly Mapper _mapper;

    public MappingTests()
    {
        _mapper = MapsterConfiguration.GetMapper();
    }
    
    [Theory]
    [InlineData(typeof(CreateVolunteerRequest), typeof(CreateVolunteerCommand))]
    [InlineData(typeof(CreateVolunteerResult), typeof(CreateVolunteerResponse))]
    public void ShouldSupportMappingFromSourceToDestination(Type source, Type destination)
    {
        var instance = GetInstanceOf(source);

        _mapper.Map(instance, source, destination);
    }
    
    private object GetInstanceOf(Type type)
    {
        if (type.GetConstructor(Type.EmptyTypes) != null)
            return Activator.CreateInstance(type)!;

        // Type without parameterless constructor
        return RuntimeHelpers.GetUninitializedObject(type);
    }
}