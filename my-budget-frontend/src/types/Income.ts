import { FilterPeriodType } from "../enums";

export interface Income {
  id: string;
  description: string;
  amount: number;
  date: string;
}

export interface IncomeInput {
  description: string;
  amount: number;
  date: string;
}

export type IncomeTableProps = {
  incomes: Income[];
  onReload: () => void;
  onEdit: (income: Income) => void;
};

export type IncomeFormProps = Readonly<{
  onSubmit: (data: Omit<Income, "id">) => void;
  loading?: boolean;
  initialData?: Partial<Omit<Income, "id">>;
  submitLabel?: string;
}>;

export interface GetIncomesParams {
  periodType: FilterPeriodType;
  startDate?: string;
  endDate?: string;
}

export interface UseIncomesParams {
  periodType: FilterPeriodType;
  startDate?: string;
  endDate?: string;
  reloadTrigger?: number;
}

export interface IncomeFilterProps {
  periodType: FilterPeriodType;
  onPeriodTypeChange: (periodType: FilterPeriodType) => void;
  startDate?: string;
  endDate?: string;
  onStartDateChange: (date: string) => void;
  onEndDateChange: (date: string) => void;
}