import type { TrackingOrder } from "../models/TrackingModels";

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? "https://localhost:5051";

export class TrackingService {
  async getByOrderCode(orderCode: string): Promise<TrackingOrder> {
    let response: Response;
    try {
      response = await fetch(`${apiBaseUrl}/api/tracking/${encodeURIComponent(orderCode)}`);
    } catch {
      throw new Error("Falha de conexao com a API. Verifique se o backend esta ativo.");
    }

    if (!response.ok) {
      if (response.status === 404) {
        throw new Error("Codigo nao encontrado.");
      }

      throw new Error("Falha ao consultar rastreio.");
    }

    return response.json() as Promise<TrackingOrder>;
  }
}
