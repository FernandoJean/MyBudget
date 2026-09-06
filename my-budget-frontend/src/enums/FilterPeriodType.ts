export enum FilterPeriodType {
  All = 0,
  Last7Days = 1,
  Last30Days = 2,
  Last3Months = 3,
  Interval = 4,
}

export const FilterPeriodTypeLabels: Record<FilterPeriodType, string> = {
  [FilterPeriodType.All]: "Todos",
  [FilterPeriodType.Last7Days]: "Últimos 7 dias",
  [FilterPeriodType.Last30Days]: "Últimos 30 dias",
  [FilterPeriodType.Last3Months]: "Últimos 3 meses",
  [FilterPeriodType.Interval]: "Intervalo",
};
