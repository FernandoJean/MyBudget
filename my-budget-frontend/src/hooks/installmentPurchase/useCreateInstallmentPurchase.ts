import { useCallback, useState } from "react";
import { CreateInstallmentPurchaseDto } from "../../types";
import { createInstallmentPurchaseApi } from "../../api";

export function useCreateInstallmentPurchase() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createInstallmentPurchase = useCallback(async (data: CreateInstallmentPurchaseDto): Promise<boolean> => {
    setIsLoading(true);
    setError(null);

    try {
      await createInstallmentPurchaseApi(data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao cadastrar parcelamento.",
      );
      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  return { createInstallmentPurchase, isLoading, error };
}