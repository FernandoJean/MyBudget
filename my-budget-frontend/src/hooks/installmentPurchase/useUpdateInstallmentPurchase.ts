import { useCallback, useState } from "react";
import { UpdateInstallmentPurchaseDto } from "../../types";
import { updateInstallmentPurchaseApi } from "../../api";

export function useUpdateInstallmentPurchase() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updateInstallmentPurchase = useCallback(async (id: string, data: UpdateInstallmentPurchaseDto): Promise<boolean> => {
    setIsLoading(true);
    setError(null);

    try {
      await updateInstallmentPurchaseApi(id, data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao atualizar parcelamento.",
      );
      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  return { updateInstallmentPurchase, isLoading, error };
}