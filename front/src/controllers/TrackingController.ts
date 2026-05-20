import type { TrackingOrder } from "../models/TrackingModels";
import { TrackingService } from "../services/TrackingService";

export class TrackingController {
  private readonly trackingService: TrackingService;

  constructor(trackingService = new TrackingService()) {
    this.trackingService = trackingService;
  }

  async consult(orderCode: string): Promise<TrackingOrder> {
    const cleanCode = orderCode.trim();
    if (!cleanCode) {
      throw new Error("Informe o codigo do pedido.");
    }

    return this.trackingService.getByOrderCode(cleanCode);
  }

  formatUnixTime(unixSeconds: number): string {
    if (!unixSeconds) {
      return "Sem data";
    }

    return new Date(unixSeconds * 1000).toLocaleString("pt-BR", {
      dateStyle: "short",
      timeStyle: "short"
    });
  }

  normalizeText(text?: string): string {
    if (!text) {
      return "";
    }

    const hasBrokenPattern = /Ã.|â.|�/.test(text);
    if (!hasBrokenPattern) {
      return text;
    }

    try {
      const bytes = Uint8Array.from([...text].map((char) => char.charCodeAt(0)));
      const decoded = new TextDecoder("utf-8").decode(bytes);
      return decoded || text;
    } catch {
      return text;
    }
  }
}
