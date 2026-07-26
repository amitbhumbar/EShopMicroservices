namespace Shopping.Web.Models.Ordering;

public record OrderModel(
    Guid Id,
    Guid CustomerId,
    string OrderName,
    AddressModule ShippingAddress,
    AddressModule BillingAddress,
    PaymentModule Payment,
    OrderStatus Status,
    List<OrderItemModule> OrderItems
    );

public record OrderItemModule(Guid OrderId, Guid ProductId, int Quantity, decimal Price);

public record AddressModule(string FirstName, string LastName, string EmailAddress, string AddressLine, string Country, string State, string ZipCode);

public record PaymentModule(string CardName, string CardNumber, string Expiration, string Cvv, int PaymentMethod);

public enum OrderStatus
{
    Draft = 1,
    Pending = 2,
    Completed = 3,
    Cancelled = 4
}

public record GetOrdersResponse(PaginatedResult<OrderModel> Orders);

public record GetOrdersByNameResponse(IEnumerable<OrderModel> Orders);

public record GetOrdersByCustomerResponse(IEnumerable<OrderModel> Orders);