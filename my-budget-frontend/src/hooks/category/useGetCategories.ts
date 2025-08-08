import { useEffect, useState } from "react";
import { Category, UseCategoriesParams } from "../../types";
import { getCategories } from "../../api";

export function useCategories({ reloadTrigger }: UseCategoriesParams) {
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchCategories() {
      setLoading(true);
      setError(null);

      try {
        const data = await getCategories();
        setCategories(data);
      } catch (err: unknown) {
        if (err instanceof Error) {
          setError(err.message);
        } else {
          setError("Erro desconhecido ao buscar categorias.");
        }
      } finally {
        setLoading(false);
      }
    }

    fetchCategories();
  }, [reloadTrigger]);

  return { categories, loading, error };
}
