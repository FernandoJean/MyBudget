import { useCallback, useState } from "react";
import { createPaymentCard as createPaymentCardApi } from "../../api";
import { PaymentCardInput, PaymentCard } from "../../types";

export function useCreatePaymentCard() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createPaymentCard = useCallback(
    async (data: PaymentCardInput): Promise<PaymentCard | null> => {
      setIsLoading(true);
      setError(null);

      try {
        const result = await createPaymentCardApi(data);
        return result;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao criar cartão.",
        );

        return null;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    createPaymentCard,
    isLoading,
    error,
    clearError,
  };
}
