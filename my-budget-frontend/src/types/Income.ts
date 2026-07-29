import { FilterPeriodType } from "../enums";

export interface Income {
  id: string;
  description: string;
  amount: number;
  transactionDate: string;
}

export interface IncomeInput {
  description: string;
  amount: number;
  transactionDate: string;
}

export type IncomeTableProps = {
  incomes: Income[];
  onReload: () => void;
  onEdit: (income: Income) => void;
};

// 🎯 Propriedade isLoading adicionada como opcional
export type IncomeFormProps = Readonly<{
  initialData?: Readonly<IncomeInput>;
  onSubmit: (income: IncomeInput) => void;
  isLoading?: boolean;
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
