using Mapster;
using RedCross.Application.CQRSHandlers.Volunteers.Commands.CreateVolunteer;

namespace RedCross.API.Endpoints.Volunteer;

public record CreateVolunteerRequest(VolunteerDto Volunteer);

public record CreateVolunteerResponse(Guid VolunteerId);

public class CreateVolunteer : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/volunteers", async (CreateVolunteerRequest request, ISender sender) =>
        {
            var command = request.Adapt<CreateVolunteerCommand>();
            
            var result = await sender.Send(command);
            
            var response = result.Adapt<CreateVolunteerResponse>();
            
            return Results.Created($"/volunteers/{response.VolunteerId}", response);
        })
        .WithName("CreateVolunteer")
        .Produces<CreateVolunteerResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Create Volunteer")
        .WithDescription("Create Volunteer");;
    }
}