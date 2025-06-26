import { useState } from "react";
import { patchExpense } from "../../api";
import { PaymentStatus } from "../../enums";

export function usePatchExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handlePatchExpense(id: string, paymentStatus: PaymentStatus) {
    setLoading(true);
    setError(null);

    try {
      await patchExpense(id, paymentStatus);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError(
          "Erro desconhecido ao atualizar status de pagamento da despesa."
        );
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handlePatchExpense,
    loading,
    error,
  };
}
