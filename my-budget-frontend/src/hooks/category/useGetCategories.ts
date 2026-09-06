import { useEffect, useState, useCallback } from "react";
import { Category, UseCategoriesParams } from "../../types";
import { getCategories } from "../../api";

export function useCategories({ reloadTrigger }: UseCategoriesParams = {}) {
  const [categories, setCategories] = useState<Category[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchCategories = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getCategories(signal);
        setCategories(data);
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
            : "Erro desconhecido ao buscar categorias.",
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

    fetchCategories(controller.signal);

    return () => controller.abort();
  }, [fetchCategories, reloadTrigger]);

  return { categories, isLoading, error, fetchCategories };
}
