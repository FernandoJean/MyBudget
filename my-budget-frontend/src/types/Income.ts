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
  onEdit?: (income: Income) => void;
  onDelete?: (id: string) => void;
};

export type IncomeFormProps = Readonly<{
  onSubmit: (data: Omit<Income, "id">) => void;
  loading?: boolean;
  initialData?: Partial<Omit<Income, "id">>;
  submitLabel?: string;
}>;
