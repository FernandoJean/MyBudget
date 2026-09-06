import { useState, useCallback } from "react";
import { patchExpense as patchExpenseApi } from "../../api";
import { PaymentStatus } from "../../enums";

export function usePatchExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const patchExpense = useCallback(
    async (id: string, paymentStatus: PaymentStatus): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await patchExpenseApi(id, paymentStatus);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar status de pagamento da despesa.",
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
    patchExpense,
    isLoading,
    error,
    clearError,
  };
}
