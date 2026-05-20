export interface TrackingLocation {
  locationName?: string;
  locationTypeName?: string;
  longitude?: string;
  latitude?: string;
  fullAddress?: string;
}

export interface TrackingRecord {
  trackingCode?: string;
  trackingName?: string;
  description?: string;
  buyerDescription?: string;
  sellerDescription?: string;
  actualTime: number;
  milestoneName?: string;
  currentLocation: TrackingLocation;
  nextLocation: TrackingLocation;
}

export interface TrackingOrder {
  orderCode: string;
  clientOrderId?: string;
  receiverName?: string;
  receiverTypeName?: string;
  isInstantOrder: boolean;
  isShopeeMarketOrder: boolean;
  deliverType: number;
  records: TrackingRecord[];
}
