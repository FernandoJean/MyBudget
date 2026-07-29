export type DailyData = {
  transactionDate: string;
  salary: number;
  cost: number;
  unpaidCost: number;
  isToday?: boolean;
};

export type BurndownChartResponse = {
  dailyData: DailyData[];
};

export type BurndownTooltipPayloadItem = {
  name: string;
  value: number;
  stroke: string;
  dataKey: string;
  payload: DailyData;
};

export type BurndownCustomTooltipProps = {
  active?: boolean;
  payload?: BurndownTooltipPayloadItem[];
  label?: string;
};
