import { DashboardSummary } from "../types";
import { handleApiResponse, authenticatedFetch, API_BASE_URL } from "../utils";

export async function getDashboardSummary(
  signal?: AbortSignal,
): Promise<DashboardSummary> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/dashboard/summary`,
    { signal },
  );

  return handleApiResponse<DashboardSummary>(response);
}
