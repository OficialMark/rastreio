namespace TrackingConsultant.Domain.Models;

public sealed class TrackingLocation
{
    public string? LocationName { get; init; }
    public string? LocationTypeName { get; init; }
    public string? Longitude { get; init; }
    public string? Latitude { get; init; }
    public string? FullAddress { get; init; }
}
