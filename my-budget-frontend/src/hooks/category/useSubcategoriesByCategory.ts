import { useCallback, useEffect, useState } from "react";
import { getSubcategoriesByCategoryId } from "../../api";
import { Subcategory } from "../../types";

export function useSubCategoriesByCategory(categoryId?: string) {
  const [subCategories, setSubCategories] = useState<Subcategory[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchSubCategories = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      if (!categoryId) {
        setSubCategories([]);
        return false;
      }

      setIsLoading(true);
      setError(null);

      try {
        const data = await getSubcategoriesByCategoryId(categoryId, signal);
        setSubCategories(data);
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
            : "Erro desconhecido ao buscar subcategorias.",
        );
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [categoryId],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchSubCategories(controller.signal);

    return () => controller.abort();
  }, [fetchSubCategories]);

  return { subCategories, isLoading, error, fetchSubCategories };
}
