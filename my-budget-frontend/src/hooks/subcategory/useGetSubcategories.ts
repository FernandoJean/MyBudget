import { useCallback, useEffect, useState } from "react";
import { Subcategory, UseSubcategoriesParams } from "../../types";
import { getAllSubcategories } from "../../api";

export function useSubcategories({ reloadTrigger }: UseSubcategoriesParams) {
  const [subcategories, setSubcategories] = useState<Subcategory[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchSubcategories = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getAllSubcategories(signal);
        setSubcategories(data);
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
    [],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchSubcategories(controller.signal);

    return () => controller.abort();
  }, [fetchSubcategories, reloadTrigger]);

  return {
    subcategories,
    isLoading,
    error,
    fetchSubcategories,
    refetch: fetchSubcategories,
  };
}
