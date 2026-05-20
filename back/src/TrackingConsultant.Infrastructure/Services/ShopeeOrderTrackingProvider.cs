using System.Text.Json;
using System.Text.Json.Serialization;
using TrackingConsultant.Application.Interfaces;
using TrackingConsultant.Domain.Models;

namespace TrackingConsultant.Infrastructure.Services;

public sealed class ShopeeOrderTrackingProvider : IOrderTrackingProvider
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public ShopeeOrderTrackingProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TrackingOrder?> GetTrackingByOrderCodeAsync(string orderCode, CancellationToken cancellationToken)
    {
        var encodedCode = Uri.EscapeDataString(orderCode.Trim());
        var requestUri = $"shipment/order/open/order/get_order_info?spx_tn={encodedCode}&language_code=pt";

        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<ShopeeTrackingResponse>(stream, JsonSerializerOptions, cancellationToken);

        if (payload?.RetCode != 0 || payload.Data?.SlsTrackingInfo is null)
        {
            return null;
        }

        var fulfillmentInfo = payload.Data.FulfillmentInfo;
        var trackingInfo = payload.Data.SlsTrackingInfo;

        var records = trackingInfo.Records
            .Select(record => new TrackingRecord
            {
                TrackingCode = record.TrackingCode,
                TrackingName = record.TrackingName,
                Description = record.Description,
                BuyerDescription = record.BuyerDescription,
                SellerDescription = record.SellerDescription,
                ActualTime = record.ActualTime,
                MilestoneName = record.MilestoneName,
                CurrentLocation = new TrackingLocation
                {
                    LocationName = record.CurrentLocation?.LocationName,
                    LocationTypeName = record.CurrentLocation?.LocationTypeName,
                    Longitude = record.CurrentLocation?.Longitude,
                    Latitude = record.CurrentLocation?.Latitude,
                    FullAddress = record.CurrentLocation?.FullAddress
                },
                NextLocation = new TrackingLocation
                {
                    LocationName = record.NextLocation?.LocationName,
                    LocationTypeName = record.NextLocation?.LocationTypeName,
                    Longitude = record.NextLocation?.Longitude,
                    Latitude = record.NextLocation?.Latitude,
                    FullAddress = record.NextLocation?.FullAddress
                }
            })
            .ToArray();

        return new TrackingOrder
        {
            OrderCode = trackingInfo.SlsTrackingNumber ?? orderCode,
            ClientOrderId = trackingInfo.ClientOrderId,
            ReceiverName = trackingInfo.ReceiverName,
            ReceiverTypeName = trackingInfo.ReceiverTypeName,
            IsInstantOrder = payload.Data.IsInstantOrder,
            IsShopeeMarketOrder = payload.Data.IsShopeeMarketOrder,
            DeliverType = fulfillmentInfo?.DeliverType ?? 0,
            Records = records
        };
    }

    private sealed class ShopeeTrackingResponse
    {
        [JsonPropertyName("retcode")]
        public int RetCode { get; init; }

        [JsonPropertyName("data")]
        public ShopeeData? Data { get; init; }
    }

    private sealed class ShopeeData
    {
        [JsonPropertyName("fulfillment_info")]
        public ShopeeFulfillmentInfo? FulfillmentInfo { get; init; }

        [JsonPropertyName("sls_tracking_info")]
        public ShopeeTrackingInfo? SlsTrackingInfo { get; init; }

        [JsonPropertyName("is_instant_order")]
        public bool IsInstantOrder { get; init; }

        [JsonPropertyName("is_shopee_market_order")]
        public bool IsShopeeMarketOrder { get; init; }
    }

    private sealed class ShopeeFulfillmentInfo
    {
        [JsonPropertyName("deliver_type")]
        public int DeliverType { get; init; }
    }

    private sealed class ShopeeTrackingInfo
    {
        [JsonPropertyName("sls_tn")]
        public string? SlsTrackingNumber { get; init; }

        [JsonPropertyName("client_order_id")]
        public string? ClientOrderId { get; init; }

        [JsonPropertyName("receiver_name")]
        public string? ReceiverName { get; init; }

        [JsonPropertyName("receiver_type_name")]
        public string? ReceiverTypeName { get; init; }

        [JsonPropertyName("records")]
        public IReadOnlyCollection<ShopeeTrackingRecord> Records { get; init; } = Array.Empty<ShopeeTrackingRecord>();
    }

    private sealed class ShopeeTrackingRecord
    {
        [JsonPropertyName("tracking_code")]
        public string? TrackingCode { get; init; }

        [JsonPropertyName("tracking_name")]
        public string? TrackingName { get; init; }

        [JsonPropertyName("description")]
        public string? Description { get; init; }

        [JsonPropertyName("buyer_description")]
        public string? BuyerDescription { get; init; }

        [JsonPropertyName("seller_description")]
        public string? SellerDescription { get; init; }

        [JsonPropertyName("actual_time")]
        public long ActualTime { get; init; }

        [JsonPropertyName("milestone_name")]
        public string? MilestoneName { get; init; }

        [JsonPropertyName("current_location")]
        public ShopeeLocation? CurrentLocation { get; init; }

        [JsonPropertyName("next_location")]
        public ShopeeLocation? NextLocation { get; init; }
    }

    private sealed class ShopeeLocation
    {
        [JsonPropertyName("location_name")]
        public string? LocationName { get; init; }

        [JsonPropertyName("location_type_name")]
        public string? LocationTypeName { get; init; }

        [JsonPropertyName("lng")]
        public string? Longitude { get; init; }

        [JsonPropertyName("lat")]
        public string? Latitude { get; init; }

        [JsonPropertyName("full_address")]
        public string? FullAddress { get; init; }
    }
}
