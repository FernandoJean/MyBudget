export type PieChartItem = {
  name: string;
  total: number;
  percent: number;
};

export type BaseExpensePieChartProps = {
  title: string;
  subtitle: string;
  isLoading: boolean;
  error: string | null;
  hasData: boolean;
  totalGeneral: number;
  enriched: PieChartItem[];
  handleFilterChange: (start: string, end: string) => void;
  getColor: (index: number, name: string) => string;
};
