import { useEffect, useState } from "react";
import { SubCategory } from "../types/SubCategory";
import { getAllSubCategories } from "../api/subCategory";

export function useSubCategories() {
  const [subCategories, setSubCategories] = useState<SubCategory[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchSubCategories() {
      setLoading(true);
      setError(null);

      try {
        const data = await getAllSubCategories();
        setSubCategories(data);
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

    fetchSubCategories();
  }, []);

  return {
    subCategories,
    loading,
    error,
  };
}
