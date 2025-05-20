import { PaymentStatus } from "../enums/PaymentStatus";

export interface ExpenseInput {
  date: string;
  amount: number;
  description: string;
  paymentStatus: PaymentStatus;
  subCategoryId: string;
}