export enum PaymentStatus {
  Unpaid = "Unpaid",
  Paid = "Paid",
}

export const PaymentStatusLabels: Record<PaymentStatus, string> = {
  [PaymentStatus.Paid]: "Pago",
  [PaymentStatus.Unpaid]: "Pendente",
};
