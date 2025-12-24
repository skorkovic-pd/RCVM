using Mapster;
using RedCross.Application.Common.UtilityClasses;
using RedCross.Application.CQRSHandlers.Volunteers.Queries.GetVolunteers;

namespace RedCross.API.Endpoints.Volunteer;

public record GetVolunteersWithPaginationResponse(PaginatedResult<VolunteerDto> Volunteers);

public class GetVolunteersWithPagination : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/volunteers", async ([AsParameters] PaginationRequest request, ISender sender) =>
        {
            var result = await sender.Send(new GetVolunteersQuery(request));
            
            var response = result.Adapt<GetVolunteersWithPaginationResponse>();
            
            return Results.Ok(response);
        })
        .WithName("GetVolunteers")
        .Produces<GetVolunteersWithPaginationResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Get Volunteers")
        .WithDescription("Get Volunteers");
    }
}