using FuelTrack.Api.Features.Client.Domain;

namespace FuelTrack.Api.Features.Client.Data;

public class InMemoryClientRepository : IClientRepository
{
    public Task<ClientKpis> GetClientKpisAsync(string? clientId = null)
    {
        var kpis = new ClientKpis
        {
            TotalOrders = 8,
            ActiveOrders = 3,
            DeliveredOrders = 4,
            PendingOrders = 2,
            CancelledOrders = 1,
            TotalGallons = 24500,
            TotalSpent = 339750.00m,
            AverageOrderAmount = 42468.75m,
            LastOrderDate = "2026-06-07",
            NextDeliveryDate = "2026-06-10",
            OrdersByStatus = new List<ClientKpiStatusItem>
            {
                new ClientKpiStatusItem { Status = "Pending", Count = 2 },
                new ClientKpiStatusItem { Status = "Scheduled", Count = 1 },
                new ClientKpiStatusItem { Status = "OnRoute", Count = 2 },
                new ClientKpiStatusItem { Status = "Delivered", Count = 4 },
                new ClientKpiStatusItem { Status = "Cancelled", Count = 1 }
            }
        };

        return Task.FromResult(kpis);
    }
}
