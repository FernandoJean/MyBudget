import { useCallback, useEffect, useState } from "react";
import { Subcategory, UseSubcategoriesParams } from "../../types";
import { getAllSubcategories } from "../../api";

export function useSubcategories({ reloadTrigger }: UseSubcategoriesParams) {
  const [subcategories, setSubcategories] = useState<Subcategory[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchSubcategories = useCallback(async (): Promise<boolean> => {
    setLoading(true);
    setError(null);

    try {
      const data = await getAllSubcategories();
      setSubcategories(data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao buscar subcategorias."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();

    fetchSubcategories();

    return () => controller.abort();
  }, [reloadTrigger]);

  return {
    subcategories,
    loading,
    error,
    fetchSubcategories,
  };
}
