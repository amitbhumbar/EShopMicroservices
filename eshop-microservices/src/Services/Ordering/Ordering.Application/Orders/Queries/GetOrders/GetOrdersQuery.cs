using BuildingBlocks.Pegination;

namespace Ordering.Application.Odrers.Queries.GetOrders;

public record GetOrdersQuery(PaginationRequest PaginationRequest): IQuery<GetOrdersResult>;
public record GetOrdersResult(PaginatedResult<OrderDto> Orders);