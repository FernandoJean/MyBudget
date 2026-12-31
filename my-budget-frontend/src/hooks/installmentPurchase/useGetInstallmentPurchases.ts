import { useCallback, useEffect, useState } from "react";
import { InstallmentPurchase } from "../../types";
import { getAllInstallmentPurchases } from "../../api";

export function useGetInstallmentPurchases() {
  const [installmentPurchases, setInstallmentPurchases] = useState<
    InstallmentPurchase[]
  >([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchInstallmentPurchases = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getAllInstallmentPurchases(signal);
        setInstallmentPurchases(data);
        return true;
      } catch (err: unknown) {
        if (err instanceof Error && err.name === "AbortError") {
          return false;
        }

        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao buscar parcelamentos.",
        );
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchInstallmentPurchases(controller.signal);

    return () => controller.abort();
  }, [fetchInstallmentPurchases]);

  return {
    installmentPurchases,
    isLoading,
    error,
    refetch: fetchInstallmentPurchases,
  };
}
