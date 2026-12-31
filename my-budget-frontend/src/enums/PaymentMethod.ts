export enum PaymentMethod {
  Pix = 1,
  CreditCard = 2,
  DebitCard = 3,
  Cash = 4,
  BankTransfer = 5,
  BankSlip = 6,
  Financing = 7,
}

export const PaymentMethodLabels: Record<PaymentMethod, string> = {
  [PaymentMethod.Pix]: "Pix",
  [PaymentMethod.CreditCard]: "Cartão de Crédito",
  [PaymentMethod.DebitCard]: "Cartão de Débito",
  [PaymentMethod.Cash]: "Dinheiro",
  [PaymentMethod.BankTransfer]: "Transferência Bancária",
  [PaymentMethod.BankSlip]: "Carnê",
  [PaymentMethod.Financing]: "Financiamento",
};
