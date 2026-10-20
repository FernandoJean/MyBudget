import { AmountType } from "../enums";

export interface RecurringExpense {
  id: string;
  title: string;
  amountType: AmountType;
  baseAmount: number;
  dueDay: number;
  isActive: boolean;
  subCategoryId: string;
  observation: string | null;
}

export interface CreateRecurringExpenseDto {
  subCategoryId: string;
  title: string;
  amountType: AmountType;
  baseAmount: number;
  dueDay: number;
  observation?: string | null;
}

export interface UpdateRecurringExpenseDto {
  subCategoryId: string;
  title: string;
  amountType: AmountType;
  baseAmount: number;
  dueDay: number;
  observation?: string | null;
}

export interface UseRecurringExpensesParams {
  reloadTrigger?: number;
}