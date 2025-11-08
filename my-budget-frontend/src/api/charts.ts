import { BurndownChartResponse, DailyData } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function getBurndownData(
  startDate: string,
  endDate: string
): Promise<DailyData[]> {
  const queryParams = new URLSearchParams({
    startDate,
    endDate,
  });

  const response = await fetch(
    `${API_BASE_URL}/v1/charts/burndown?${queryParams.toString()}`,
    {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  const result = await handleApiResponse<BurndownChartResponse>(response);

  return result.data;
}
