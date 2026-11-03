import { PaymentCard, PaymentCardInput } from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
} from "../utils";

export async function createPaymentCard(
  card: PaymentCardInput,
  signal?: AbortSignal,
): Promise<PaymentCard> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/payment-cards`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(card),
      signal,
    },
  );

  return handleApiResponse<PaymentCard>(response);
}

export async function getPaymentCards(
  signal?: AbortSignal,
): Promise<PaymentCard[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/payment-cards`,
    { signal },
  );

  return handleApiResponse<PaymentCard[]>(response);
}

export async function getPaymentCardById(
  id: string,
  signal?: AbortSignal,
): Promise<PaymentCard> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/payment-cards/${id}`,
    { signal },
  );

  return handleApiResponse<PaymentCard>(response);
}

export async function updatePaymentCard(
  id: string,
  data: PaymentCardInput,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/payment-cards/${id}`,
    {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}

export async function deletePaymentCard(
  id: string,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/payment-cards/${id}`,
    {
      method: "DELETE",
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}
