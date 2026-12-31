import {
  InstallmentPurchase,
  InstallmentPurchaseDetail,
  CreateInstallmentPurchaseDto,
  UpdateInstallmentPurchaseDto,
} from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
} from "../utils";

const BASE_URL = `${API_BASE_URL}/v1/installment-purchases`;

export async function getAllInstallmentPurchases(
  signal?: AbortSignal,
): Promise<InstallmentPurchase[]> {
  const response = await authenticatedFetch(BASE_URL, { signal });

  return handleApiResponse<InstallmentPurchase[]>(response);
}

export async function getInstallmentPurchaseById(
  id: string,
  signal?: AbortSignal,
): Promise<InstallmentPurchaseDetail> {
  const response = await authenticatedFetch(`${BASE_URL}/${id}`, { signal });

  return handleApiResponse<InstallmentPurchaseDetail>(response);
}

export async function createInstallmentPurchaseApi(
  data: CreateInstallmentPurchaseDto,
  signal?: AbortSignal,
): Promise<{ id: string }> {
  const response = await authenticatedFetch(BASE_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
    signal,
  });

  return handleApiResponse<{ id: string }>(response);
}

export async function updateInstallmentPurchaseApi(
  id: string,
  data: UpdateInstallmentPurchaseDto,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(`${BASE_URL}/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
    signal,
  });

  return handleApiNoContentResponse(response);
}

export async function deleteInstallmentPurchaseApi(
  id: string,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(`${BASE_URL}/${id}`, {
    method: "DELETE",
    signal,
  });

  return handleApiNoContentResponse(response);
}
