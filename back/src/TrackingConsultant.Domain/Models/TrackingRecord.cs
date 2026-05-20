namespace TrackingConsultant.Domain.Models;

public sealed class TrackingRecord
{
    public string? TrackingCode { get; init; }
    public string? TrackingName { get; init; }
    public string? Description { get; init; }
    public string? BuyerDescription { get; init; }
    public string? SellerDescription { get; init; }
    public long ActualTime { get; init; }
    public string? MilestoneName { get; init; }
    public TrackingLocation CurrentLocation { get; init; } = new();
    public TrackingLocation NextLocation { get; init; } = new();
}
