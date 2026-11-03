import { useCallback, useEffect, useState } from "react";
import { PaymentCard, UsePaymentCardsParams } from "../../types";
import { getPaymentCards } from "../../api";

export function usePaymentCards({ reloadTrigger }: UsePaymentCardsParams = {}) {
  const [paymentCards, setPaymentCards] = useState<PaymentCard[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchPaymentCards = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getPaymentCards(signal);
        setPaymentCards(data);
        return true;
      } catch (err: unknown) {
        if (
          err instanceof Error &&
          (err.name === "AbortError" || err.name === "CanceledError")
        ) {
          return false;
        }

        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao buscar cartões.",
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

    void fetchPaymentCards(controller.signal);

    return () => controller.abort();
  }, [fetchPaymentCards, reloadTrigger]);

  return {
    paymentCards,
    isLoading,
    error,
    fetchPaymentCards,
    refetch: fetchPaymentCards,
  };
}
