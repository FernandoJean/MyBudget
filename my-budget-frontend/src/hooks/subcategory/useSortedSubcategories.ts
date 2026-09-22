import { useCallback, useMemo, useState } from "react";
import { SortBySubcategories, SortDirection, Subcategory } from "../../types";

type SortState = {
  column: SortBySubcategories | null;
  direction: SortDirection;
};

function compareValues(
  a: Subcategory[SortBySubcategories],
  b: Subcategory[SortBySubcategories],
): number {
  if (a == null && b == null) return 0;
  if (a == null) return 1;
  if (b == null) return -1;

  if (typeof a === "string" && typeof b === "string") {
    return a.localeCompare(b, "pt-BR", { sensitivity: "base" });
  }

  return Number(a) - Number(b);
}

export function useSortedSubcategories(subcategories: Subcategory[] = []) {
  const [sortState, setSortState] = useState<SortState>({
    column: null,
    direction: "asc",
  });

  const handleSort = useCallback((column: SortBySubcategories) => {
    setSortState((prev) => {
      if (prev.column === column) {
        return {
          column,
          direction: prev.direction === "asc" ? "desc" : "asc",
        };
      }
      return { column, direction: "asc" };
    });
  }, []);

  const sortedSubcategories = useMemo(() => {
    const { column, direction } = sortState;
    if (!column || !subcategories?.length) return subcategories;

    return [...subcategories].sort((a, b) => {
      const result = compareValues(a[column], b[column]);
      return direction === "asc" ? result : -result;
    });
  }, [subcategories, sortState]);

  return {
    sortBySubcategories: sortState.column,
    sortDirection: sortState.direction,
    handleSort,
    sortedSubcategories,
  };
}
