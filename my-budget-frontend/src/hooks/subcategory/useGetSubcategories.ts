import { useEffect, useState } from "react";
import { Subcategory, UseSubcategoriesParams } from "../../types";
import { getAllSubcategories } from "../../api";

export function useSubcategories({ reloadTrigger }: UseSubcategoriesParams) {
  const [subcategories, setSubcategories] = useState<Subcategory[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchSubcategories() {
      setLoading(true);
      setError(null);

      try {
        const data = await getAllSubcategories();
        setSubcategories(data);
      } catch (err: unknown) {
        if (err instanceof Error) {
          setError(err.message);
        } else {
          setError("Erro desconhecido ao buscar subcategorias.");
        }
      } finally {
        setLoading(false);
      }
    }

    fetchSubcategories();
  }, [reloadTrigger]);

  return {
    subcategories,
    loading,
    error,
  };
}
