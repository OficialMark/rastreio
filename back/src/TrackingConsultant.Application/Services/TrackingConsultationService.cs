using TrackingConsultant.Application.Interfaces;
using TrackingConsultant.Domain.Models;

namespace TrackingConsultant.Application.Services;

public sealed class TrackingConsultationService : ITrackingConsultationService
{
    private readonly IOrderTrackingProvider _orderTrackingProvider;

    public TrackingConsultationService(IOrderTrackingProvider orderTrackingProvider)
    {
        _orderTrackingProvider = orderTrackingProvider;
    }

    public async Task<TrackingOrder?> ConsultAsync(string orderCode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(orderCode))
        {
            return null;
        }

        var tracking = await _orderTrackingProvider.GetTrackingByOrderCodeAsync(orderCode, cancellationToken);
        if (tracking is null)
        {
            return null;
        }

        var orderedRecords = tracking.Records
            .OrderByDescending(record => record.ActualTime)
            .ToArray();

        return new TrackingOrder
        {
            OrderCode = tracking.OrderCode,
            ClientOrderId = tracking.ClientOrderId,
            ReceiverName = tracking.ReceiverName,
            ReceiverTypeName = tracking.ReceiverTypeName,
            IsInstantOrder = tracking.IsInstantOrder,
            IsShopeeMarketOrder = tracking.IsShopeeMarketOrder,
            DeliverType = tracking.DeliverType,
            Records = orderedRecords
        };
    }
}
