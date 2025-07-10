import { useState } from "react";
import { createIncome } from "../../api";
import { IncomeInput } from "../../types";

export function useCreateIncome() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleCreateIncome(income: IncomeInput) {
    setLoading(true);
    setError(null);

    try {
      const result = await createIncome(income);
      return result;
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao criar receita.");
      }
    } finally {
      setLoading(false);
    }
  }

  return { handleCreateIncome, loading, error };
}
