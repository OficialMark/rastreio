using TrackingConsultant.Domain.Models;

namespace TrackingConsultant.Application.Interfaces;

public interface ITrackingConsultationService
{
    Task<TrackingOrder?> ConsultAsync(string orderCode, CancellationToken cancellationToken);
}
