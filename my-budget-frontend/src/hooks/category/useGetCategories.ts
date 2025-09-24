import { useEffect, useState, useCallback } from "react";
import { Category, UseCategoriesParams } from "../../types";
import { getCategories } from "../../api";

export function useCategories({ reloadTrigger }: UseCategoriesParams) {
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchCategories = useCallback(async (): Promise<boolean> => {
    setLoading(true);
    setError(null);

    try {
      const data = await getCategories();
      setCategories(data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao buscar categorias."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();

    fetchCategories();

    return () => controller.abort();
  }, [fetchCategories, reloadTrigger]);

  return { categories, loading, error, fetchCategories };
}
