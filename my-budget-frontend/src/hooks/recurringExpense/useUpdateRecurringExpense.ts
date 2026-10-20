import { useCallback, useState } from "react";
import { updateRecurringExpenseApi } from "../../api";
import { CreateRecurringExpenseDto } from "../../types";

export function useUpdateRecurringExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updateRecurringExpense = useCallback(
    async (
      id: string,
      data: CreateRecurringExpenseDto & { isActive?: boolean },
    ): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await updateRecurringExpenseApi(id, data);
        return true;
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar conta fixa.";

        setError(message);
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  return {
    updateRecurringExpense,
    isLoading,
    error,
  };
}
