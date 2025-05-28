import { PaymentStatus } from "../enums";

export function getPaymentStatusLabel(status: string): string {
  switch (status) {
    case PaymentStatus.Paid:
      return "Pago";
    case PaymentStatus.Unpaid:
      return "Não pago";
    default:
      return "Desconhecido";
  }
}

export function getPaymentStatusClass(status: string): string {
  switch (status) {
    case PaymentStatus.Paid:
      return "bg-green-100 text-green-800"; 
    case PaymentStatus.Unpaid:
      return "bg-red-100 text-red-800"; 
    default:
      return "";
  }
}