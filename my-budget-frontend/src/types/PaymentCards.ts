export interface PaymentCard {
  id: string;
  name: string;
  color: string;
  isActive: boolean;
}

export interface PaymentCardInput {
  name: string;
  color: string;
  isActive: boolean;
}

export interface PaymentCardFormProps {
  initialData?: PaymentCard;
  onSubmit: (cardData: PaymentCardInput) => void;
  isLoading?: boolean;
}

export interface PaymentCardsTableProps {
  paymentCards: PaymentCard[];
  onReload: () => void;
  onEdit: (card: PaymentCard) => void;
}

export interface UsePaymentCardsParams {
  reloadTrigger?: number;
}
