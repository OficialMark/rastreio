namespace TrackingConsultant.Domain.Models;

public sealed class TrackingOrder
{
    public string OrderCode { get; init; } = string.Empty;
    public string? ClientOrderId { get; init; }
    public string? ReceiverName { get; init; }
    public string? ReceiverTypeName { get; init; }
    public bool IsInstantOrder { get; init; }
    public bool IsShopeeMarketOrder { get; init; }
    public int DeliverType { get; init; }
    public IReadOnlyCollection<TrackingRecord> Records { get; init; } = Array.Empty<TrackingRecord>();
}
