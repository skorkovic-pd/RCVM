namespace RedCross.Application.Common.UtilityClasses;

public record PaginationRequest(int PageIndex = 0, int PageSize = 10);