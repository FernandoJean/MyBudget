import { useCallback, useState } from "react";
import { deleteInstallmentPurchaseApi } from "../../api";

export function useDeleteInstallmentPurchase() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deleteInstallmentPurchase = useCallback(async (id: string): Promise<boolean> => {
    setIsLoading(true);
    setError(null);

    try {
      await deleteInstallmentPurchaseApi(id);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir parcelamento.",
      );
      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  return { deleteInstallmentPurchase, isLoading, error };
}