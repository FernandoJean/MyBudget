import { useCallback, useEffect, useState } from "react";
import { getSubcategoriesByCategoryId } from "../../api";
import { Subcategory } from "../../types";

export function useSubCategoriesByCategory(categoryId?: string) {
  const [subCategories, setSubCategories] = useState<Subcategory[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchSubCategories = useCallback(async () => {
    if (!categoryId) return;

    setLoading(true);
    setError(null);

    try {
      const data = await getSubcategoriesByCategoryId(categoryId);
      setSubCategories(data);
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao buscar subcategorias."
      );
    } finally {
      setLoading(false);
    }
  }, [categoryId]);

  useEffect(() => {
    fetchSubCategories();
  }, [fetchSubCategories, categoryId]);

  return { subCategories, loading, error, fetchSubCategories };
}
