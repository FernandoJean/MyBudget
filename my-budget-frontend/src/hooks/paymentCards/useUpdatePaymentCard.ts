import { useState, useCallback } from "react";
import { updatePaymentCard as updatePaymentCardApi } from "../../api";
import { PaymentCardInput } from "../../types";

export function useUpdatePaymentCard() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updatePaymentCard = useCallback(
    async (id: string, data: PaymentCardInput): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await updatePaymentCardApi(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar cartão.",
        );
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    updatePaymentCard,
    isLoading,
    error,
    clearError,
  };
}
