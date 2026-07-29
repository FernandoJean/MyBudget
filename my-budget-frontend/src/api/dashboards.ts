import { DashboardSummary } from "../types";
import { handleApiResponse, authenticatedFetch, API_BASE_URL } from "../utils";

export async function getDashboardSummary(): Promise<DashboardSummary> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/dashboard/summary`,
  );

  return handleApiResponse<DashboardSummary>(response);
}
