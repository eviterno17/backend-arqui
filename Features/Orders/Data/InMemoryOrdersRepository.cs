using FuelTrack.Api.Features.Orders.Domain;

namespace FuelTrack.Api.Features.Orders.Data;

public class InMemoryOrdersRepository : IOrdersRepository
{
    private readonly List<OrderDetail> _orders = new();

    public InMemoryOrdersRepository()
    {
        // Semilla de datos de ejemplo
        _orders.Add(new OrderDetail
        {
            Id = "ORD-001",
            Code = "FT-2025-0001",
            Status = OrderStatus.OnRoute,
            Product = "Diesel B5",
            QuantityGallons = 3500,
            CreatedAt = "Creado el 01/12/2025 · 07:15",
            CreatedDate = new DateTime(2025, 12, 1, 7, 15, 0),
            Eta = "Entrega estimada hoy · 10:30",
            Plant = "Planta Callao",
            Address = "Av. Industrial 123, Callao",
            TimeWindow = "Mañana (7:00 – 11:00)",
            PaymentMethod = "Tarjeta corporativa – Visa terminada en 1234",
            Amount = 48750.00,
            VehicleId = "VEH-001",
            VehiclePlate = "ABC-123",
            DriverName = "Carlos Ramírez"
        });

        _orders.Add(new OrderDetail
        {
            Id = "ORD-002",
            Code = "FT-2025-0002",
            Status = OrderStatus.Delivered,
            Product = "Gasohol 95",
            QuantityGallons = 2000,
            CreatedAt = "Creado el 25/11/2025 · 08:50",
            CreatedDate = new DateTime(2025, 11, 25, 8, 50, 0),
            Eta = "Entregado el 25/11/2025 · 10:15",
            Plant = "Planta Lurín",
            Address = "Av. Panamericana Sur km 40, Lurín",
            TimeWindow = "Mañana (7:00 – 11:00)",
            PaymentMethod = "Tarjeta corporativa – Mastercard terminada en 5678",
            Amount = 26800.00,
            VehicleId = "VEH-002",
            VehiclePlate = "XYZ-789",
            DriverName = "Miguel Torres"
        });

        _orders.Add(new OrderDetail
        {
            Id = "ORD-003",
            Code = "FT-2025-0003",
            Status = OrderStatus.Scheduled,
            Product = "Diesel B5",
            QuantityGallons = 5000,
            CreatedAt = "Creado el 30/11/2025 · 16:10",
            CreatedDate = new DateTime(2025, 11, 30, 16, 10, 0),
            Eta = "Programado para 15/12/2025 · 07:30",
            Plant = "Planta Callao",
            Address = "Av. Industrial 123, Callao",
            TimeWindow = "Mañana (7:00 – 11:00)",
            PaymentMethod = null,
            Amount = null
        });
    }

    public Task<IEnumerable<OrderSummary>> GetOrdersAsync(OrderStatus? status = null)
    {
        var query = _orders.AsEnumerable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        return Task.FromResult(query.Select(ToSummary));
    }

    public Task<IEnumerable<OrderSummary>> GetOrderHistoryAsync(OrderStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _orders.AsEnumerable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(o => o.CreatedDate.Date >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            query = query.Where(o => o.CreatedDate.Date <= toDate.Value.Date);
        }

        return Task.FromResult(query.OrderByDescending(o => o.CreatedDate).Select(ToSummary));
    }

    public Task<OrderDetail?> GetOrderDetailAsync(string id)
    {
        var order = _orders.FirstOrDefault(o => o.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(order);
    }

    public Task<OrderDetail?> GetOrderByCodeAsync(string code)
    {
        var order = _orders.FirstOrDefault(o =>
            o.Code.Equals(code, StringComparison.OrdinalIgnoreCase) ||
            o.Id.Equals(code, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(order);
    }

    public Task<OrderDetail> CreateOrderAsync(NewOrderRequest request)
    {
        var newId = $"ORD-{_orders.Count + 1:000}";

        var newOrder = new OrderDetail
        {
            Id = newId,
            Code = $"FT-{DateTime.Now:yyyy}-{_orders.Count + 1:0000}",
            Status = OrderStatus.Scheduled,
            Product = request.FuelType,
            QuantityGallons = request.QuantityGallons,
            CreatedAt = $"Creado el {DateTime.Now:dd/MM/yyyy · HH:mm}",
            CreatedDate = DateTime.Now,
            Eta = "Entrega estimada pendiente",
            Plant = "Planta Callao",
            Address = request.Address,
            TimeWindow = request.TimeWindow,
            PaymentMethod = null,
            Amount = null
        };

        _orders.Add(newOrder);
        return Task.FromResult(newOrder);
    }

    public Task<OrderDetail?> UpdateOrderStatusAsync(string id, UpdateOrderStatusRequest request)
    {
        var order = _orders.FirstOrDefault(o => o.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (order == null) return Task.FromResult<OrderDetail?>(null);

        order.Status = request.Status;
        order.LastStatusComment = request.Comment;

        order.Eta = request.Status switch
        {
            OrderStatus.Created => "Pedido creado",
            OrderStatus.Scheduled => "Pedido programado",
            OrderStatus.OnRoute => "Pedido en ruta",
            OrderStatus.Delivered => $"Entregado el {DateTime.Now:dd/MM/yyyy · HH:mm}",
            OrderStatus.Cancelled => $"Cancelado el {DateTime.Now:dd/MM/yyyy · HH:mm}",
            _ => order.Eta
        };

        return Task.FromResult<OrderDetail?>(order);
    }

    public Task<OrderDetail?> AssignVehicleAsync(string id, AssignVehicleRequest request)
    {
        var order = _orders.FirstOrDefault(o => o.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (order == null) return Task.FromResult<OrderDetail?>(null);

        order.VehicleId = request.VehicleId;
        order.VehiclePlate = request.VehiclePlate;
        order.DriverName = request.DriverName;

        if (order.Status == OrderStatus.Created)
        {
            order.Status = OrderStatus.Scheduled;
            order.Eta = "Vehículo asignado. Entrega pendiente de programación";
        }

        return Task.FromResult<OrderDetail?>(order);
    }

    private static OrderSummary ToSummary(OrderDetail order)
    {
        return new OrderSummary
        {
            Id = order.Id,
            Code = order.Code,
            Status = order.Status,
            ScheduledAt = order.Eta,
            PlantName = order.Plant,
            FuelType = order.Product,
            QuantityGallons = order.QuantityGallons,
            VehiclePlate = order.VehiclePlate
        };
    }
}
