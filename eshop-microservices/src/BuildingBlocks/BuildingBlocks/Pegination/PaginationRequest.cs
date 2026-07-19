namespace BuildingBlocks.Pegination;

public record PaginationRequest(int PageIndex = 0, int PageSize = 10);