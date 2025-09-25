import { useCallback, useState } from "react";
import { createExpense } from "../../api";
import { ExpenseInput } from "../../types";

export function useCreateExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleCreateExpense = useCallback(async (data: ExpenseInput) => {
    setLoading(true);
    setError(null);

    try {
      const result = await createExpense(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar despesa."
      );

      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  return { handleCreateExpense, loading, error };
}
