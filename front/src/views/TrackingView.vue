<template>
  <main class="tracking-page py-5">
    <div class="container">
      <section class="hero-card mb-4">
        <div class="d-flex flex-column flex-lg-row gap-4 justify-content-between align-items-lg-center">
          <div>
            <p class="eyebrow mb-2">Painel logístico</p>
            <h1 class="display-title mb-2">Consultor de Rastreio</h1>
            <p class="hero-subtitle mb-0">
              Acompanhe cada etapa da entrega com visual profissional e informações claras de origem e destino.
            </p>
          </div>
          <div class="hero-icon-wrap">
            <i class="bi bi-box-seam"></i>
          </div>
        </div>

        <form class="row g-3 mt-3" @submit.prevent="onSubmit">
          <div class="col-12 col-lg-8">
            <label for="orderCode" class="form-label text-light-emphasis">Código de rastreio</label>
            <div class="input-group input-group-lg">
              <span class="input-group-text bg-white border-0"><i class="bi bi-upc-scan"></i></span>
              <input
                id="orderCode"
                v-model="orderCode"
                type="text"
                class="form-control border-0"
                placeholder="Ex.: BR2609253357262"
                :disabled="loading"
              />
            </div>
          </div>
          <div class="col-12 col-lg-4 d-flex align-items-end">
            <button class="btn btn-warning btn-lg w-100 fw-semibold" type="submit" :disabled="loading">
              <i class="bi bi-search me-2"></i>{{ loading ? "Consultando..." : "Consultar Pedido" }}
            </button>
          </div>
        </form>

        <div v-if="errorMessage" class="alert alert-danger mt-4 mb-0" role="alert">
          <i class="bi bi-exclamation-triangle me-2"></i>{{ errorMessage }}
        </div>
      </section>

      <section v-if="trackingOrder" class="summary-grid mb-4">
        <article class="summary-card">
          <span class="summary-label">Código</span>
          <strong>{{ trackingOrder.orderCode }}</strong>
        </article>
        <article class="summary-card">
          <span class="summary-label">Pedido cliente</span>
          <strong>{{ trackingOrder.clientOrderId || "-" }}</strong>
        </article>
        <article class="summary-card">
          <span class="summary-label">Registros</span>
          <strong>{{ trackingOrder.records.length }}</strong>
        </article>
      </section>

      <section v-if="trackingOrder" class="timeline-card">
        <div class="d-flex align-items-center justify-content-between mb-3">
          <h2 class="h5 m-0">Histórico de movimentações</h2>
          <span class="badge text-bg-primary">Shopee</span>
        </div>

        <div class="timeline">
          <article
            v-for="(record, index) in trackingOrder.records"
            :key="`${record.trackingCode}-${record.actualTime}-${index}`"
            class="timeline-item"
          >
            <div class="timeline-dot"><i class="bi bi-truck"></i></div>
            <div class="timeline-content">
              <div class="d-flex justify-content-between flex-wrap gap-2 mb-2">
                <strong>
                  {{
                    controller.normalizeText(record.trackingName) ||
                    controller.normalizeText(record.milestoneName) ||
                    "Atualização"
                  }}
                </strong>
                <span class="text-muted small">
                  <i class="bi bi-clock-history me-1"></i>{{ controller.formatUnixTime(record.actualTime) }}
                </span>
              </div>

              <p class="mb-3">
                {{
                  controller.normalizeText(record.buyerDescription) ||
                  controller.normalizeText(record.description) ||
                  "Sem descrição."
                }}
              </p>

              <div class="route-box">
                <div class="route-col">
                  <span class="route-label"><i class="bi bi-geo-alt me-1"></i>Saiu de</span>
                  <strong>{{ controller.normalizeText(record.currentLocation.locationName) || "Não informado" }}</strong>
                  <small>{{ controller.normalizeText(record.currentLocation.fullAddress) || "" }}</small>
                </div>
                <div class="route-arrow"><i class="bi bi-arrow-right"></i></div>
                <div class="route-col">
                  <span class="route-label"><i class="bi bi-flag me-1"></i>Vai para</span>
                  <strong>{{ controller.normalizeText(record.nextLocation.locationName) || "Não informado" }}</strong>
                  <small>{{ controller.normalizeText(record.nextLocation.fullAddress) || "" }}</small>
                </div>
              </div>
            </div>
          </article>
        </div>
      </section>
    </div>
  </main>
</template>

<script setup lang="ts">
import { ref } from "vue";
import { TrackingController } from "../controllers/TrackingController";
import type { TrackingOrder } from "../models/TrackingModels";

const controller = new TrackingController();
const orderCode = ref("");
const trackingOrder = ref<TrackingOrder | null>(null);
const loading = ref(false);
const errorMessage = ref("");

const onSubmit = async () => {
  loading.value = true;
  errorMessage.value = "";

  try {
    trackingOrder.value = await controller.consult(orderCode.value);
  } catch (error) {
    trackingOrder.value = null;
    errorMessage.value = error instanceof Error ? error.message : "Erro inesperado.";
  } finally {
    loading.value = false;
  }
};
</script>
