import { PaymentMethod, PaymentStatus } from "../enums";

export interface InstallmentPurchase {
  id: string;
  title: string;
  subCategoryId: string;
  paymentCardId: string | null;
  paymentMethod: keyof typeof PaymentMethod;
  totalAmount: number;
  installmentAmount: number;
  installmentCount: number;
  initialInstallment: number;
  firstDueDate: string;
  observation: string | null;
  currentInstallment: number | null;
  nextDueDate: string | null;
  remainingInstallments: number;
  remainingAmount: number;
}

export interface Installment {
  expenseId: string;
  number: number;
  amount: number;
  dueDate: string | null;
  paymentStatus: PaymentStatus;
}

export interface InstallmentPurchaseDetail {
  purchase: InstallmentPurchase;
  installments: Installment[];
}

export interface CreateInstallmentPurchaseDto {
  title: string;
  subCategoryId: string;
  paymentMethod: PaymentMethod;
  paymentCardId?: string | null;
  totalAmount: number;
  // Enviar só quando a pessoa alterar o valor sugerido
  installmentAmount?: number | null;
  installmentCount: number;
  initialInstallment: number;
  firstDueDate: string;
  observation?: string | null;
}

export interface UpdateInstallmentPurchaseDto {
  title: string;
  subCategoryId: string;
  observation?: string | null;
}
