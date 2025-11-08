export type DailyData = {
  date: string;
  salary: number;
  cost: number;
  unpaidCost: number;
  isToday?: boolean;
};

export type BurndownChartResponse = {
  data: DailyData[];
};
