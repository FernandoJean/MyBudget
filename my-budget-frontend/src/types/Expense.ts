import { FilterPeriodType, PaymentMethod, PaymentStatus } from "../enums";

export interface Expense {
  id: string;
  transactionDate: string;
  amount: number;
  description: string;
  paymentStatus: PaymentStatus;
  paymentMethod: PaymentMethod;
  paymentCardId?: string | null;
  subcategoryId: string;
  subcategoryName: string;
  observation?: string | null;
  dueDate?: string | null;
  installmentPurchaseId?: string | null;
  installmentNumber?: number | null;
}

export interface ExpenseInput {
  transactionDate: string;
  amount: number;
  description: string;
  paymentStatus: PaymentStatus;
  paymentMethod: PaymentMethod;
  paymentCardId?: string | null;
  subcategoryId: string;
  observation?: string | null;
  dueDate?: string | null;
}

export interface GetExpensesParams {
  periodType: FilterPeriodType;
  startDate?: string;
  endDate?: string;
}

export interface ExpenseFilterProps {
  periodType: FilterPeriodType;
  onPeriodTypeChange: (periodType: FilterPeriodType) => void;
  startDate?: string;
  endDate?: string;
  onStartDateChange: (date: string) => void;
  onEndDateChange: (date: string) => void;
}

export interface ExpensesTableProps {
  expenses: Expense[];
  onReload: () => void;
  onEdit: (expense: Expense) => void;
}

export interface ExpenseFormProps {
  initialData?: Readonly<ExpenseInput> | Readonly<Expense>;
  onSubmit: (expense: ExpenseInput) => void;
  subcategories: ReadonlyArray<{ id: string; name: string }>;
  isLoading?: boolean;
}

export interface UseExpensesParams {
  periodType: FilterPeriodType;
  startDate?: string;
  endDate?: string;
  reloadTrigger?: number;
}

export interface UpComingBills {
  id: string;
  amount: number;
  description: string;
  paymentMethod: PaymentMethod;
  dueDate?: string | null;
}
