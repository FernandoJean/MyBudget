import { useCallback, useState } from "react";
import { deletePaymentCard as deletePaymentCardApi } from "../../api";

export function useDeletePaymentCard() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deletePaymentCard = useCallback(
    async (id: string): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await deletePaymentCardApi(id);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao excluir cartão.",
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
    deletePaymentCard,
    isLoading,
    error,
    clearError,
  };
}
