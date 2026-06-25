namespace FuelTrack.Api.Features.Orders.Domain;

public interface IOrdersRepository
{
    Task<IEnumerable<OrderSummary>> GetOrdersAsync(OrderStatus? status = null);
    Task<IEnumerable<OrderSummary>> GetOrderHistoryAsync(OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null);
    Task<OrderDetail?> GetOrderDetailAsync(string id);
    Task<OrderDetail?> GetOrderByCodeAsync(string code);
    Task<OrderDetail> CreateOrderAsync(NewOrderRequest request);
    Task<OrderDetail?> UpdateOrderStatusAsync(string id, UpdateOrderStatusRequest request);
    Task<OrderDetail?> AssignVehicleAsync(string id, AssignVehicleRequest request);
}
