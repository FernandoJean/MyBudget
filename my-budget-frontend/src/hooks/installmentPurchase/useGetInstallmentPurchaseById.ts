import { useEffect, useState } from "react";
import { InstallmentPurchaseDetail } from "../../types";
import { getInstallmentPurchaseById } from "../../api";

// Só busca quando há um id (modal de detalhes aberto)
export function useGetInstallmentPurchaseById(id: string | null) {
  const [detail, setDetail] = useState<InstallmentPurchaseDetail | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    setDetail(null);
    setError(null);

    if (!id) return;

    const controller = new AbortController();
    setIsLoading(true);

    getInstallmentPurchaseById(id, controller.signal)
      .then(setDetail)
      .catch((err: unknown) => {
        if (controller.signal.aborted) return;

        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao buscar o parcelamento.",
        );
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoading(false);
      });

    return () => controller.abort();
  }, [id]);

  return { detail, isLoading, error };
}
