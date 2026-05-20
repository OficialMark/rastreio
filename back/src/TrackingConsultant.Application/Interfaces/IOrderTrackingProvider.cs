using TrackingConsultant.Domain.Models;

namespace TrackingConsultant.Application.Interfaces;

public interface IOrderTrackingProvider
{
    Task<TrackingOrder?> GetTrackingByOrderCodeAsync(string orderCode, CancellationToken cancellationToken);
}
