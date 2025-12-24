using Mapster;
using RedCross.Application.CQRSHandlers.Volunteers.Queries.GetVolunteerById;

namespace RedCross.API.Endpoints.Volunteer;

public record GetVolunteerByIdResponse(VolunteerDto Volunteer);

public class GetVolunteerById : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/volunteers/{id}", async (Guid Id, ISender sender) =>
            {
                var result = await sender.Send(new GetVolunteerByIdQuery(Id));
            
                var response = result.Adapt<GetVolunteerByIdResponse>();
            
                return Results.Ok(response);
            })
            .WithName("GetVolunteerById")
            .Produces<GetVolunteerByIdResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("Get Volunteer By Id")
            .WithDescription("Get Volunteer By Id");
    }
}