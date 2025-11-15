import { DashboardSummary } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function getDashboardSummary(): Promise<DashboardSummary> {
  const response = await fetch(`${API_BASE_URL}/v1/dashboard/summary`);

  return handleApiResponse<DashboardSummary>(response);
}
