import { useState, useCallback } from "react";
import { patchExpense } from "../../api";
import { PaymentStatus } from "../../enums";

export function usePatchExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handlePatchExpense = useCallback(
    async (id: string, paymentStatus: PaymentStatus): Promise<boolean> => {
      setLoading(true);
      setError(null);

      try {
        await patchExpense(id, paymentStatus);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar status de pagamento da despesa."
        );
        return false;
      } finally {
        setLoading(false);
      }
    },
    []
  );

  return {
    handlePatchExpense,
    loading,
    error,
  };
}
