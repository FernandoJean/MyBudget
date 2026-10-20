import { useCallback, useState } from "react";
import { CreateRecurringExpenseDto } from "../../types";
import { createRecurringExpenseApi } from "../../api";

export function useCreateRecurringExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createRecurringExpense = useCallback(
    async (data: CreateRecurringExpenseDto): Promise<string | null> => {
      setIsLoading(true);
      setError(null);

      try {
        const id = await createRecurringExpenseApi(data);
        return id;
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao cadastrar conta fixa.";

        setError(message);
        return null;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  return {
    createRecurringExpense,
    isLoading,
    error,
  };
}
