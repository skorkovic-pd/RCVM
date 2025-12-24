using Mapster;
using RedCross.Application.CQRSHandlers.Volunteers.Commands.DeleteVolunteer;

namespace RedCross.API.Endpoints.Volunteer;

public record DeleteVolunteerResponse(bool IsSuccess);

public class DeleteVolunteer : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/volunteers/{id}", async (Guid Id, ISender sender) =>
        {
            var result = await sender.Send(new DeleteVolunteerCommand(Id));
            
            var response = result.Adapt<DeleteVolunteerResponse>();
            
            return Results.Ok(response);
        })
        .WithName("DeleteVolunteer")
        .Produces<CreateVolunteerResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Delete Volunteer")
        .WithDescription("Delete Volunteer");
    }
}