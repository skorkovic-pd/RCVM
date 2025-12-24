using Mapster;
using RedCross.Application.CQRSHandlers.Volunteers.Commands.UpdateVolunteer;

namespace RedCross.API.Endpoints.Volunteer;

public record UpdateVolunteerRequest(VolunteerDto Volunteer);
public record UpdateVolunteerResponse(bool IsSuccess);

public class UpdateVolunteer : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/volunteers", async (UpdateVolunteerRequest request, ISender sender) =>
        {
            var command = request.Adapt<UpdateVolunteerCommand>();
        
            var result = await sender.Send(command);
        
            var response = result.Adapt<UpdateVolunteerResponse>();
        
            return Results.Ok(response);
        })
        .WithName("UpdateVolunteer")
        .Produces<UpdateVolunteerResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Update Volunteer")
        .WithDescription("Update Volunteer");
    }
}