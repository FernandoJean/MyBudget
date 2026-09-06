import { useCallback, useMemo, useState } from "react";
import { SortBySubcategories, SortDirection, Subcategory } from "../../types";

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

export function useSortedSubcategories(subcategories: Subcategory[]) {
  const [sortBySubcategories, setSortBySubcategories] =
    useState<SortBySubcategories | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback((column: SortBySubcategories) => {
    setSortBySubcategories((currentColumn) => {
      if (currentColumn === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
        return currentColumn;
      }
      setSortDirection("asc");
      return column;
    });
  }, []);

  const sortedSubcategories = useMemo(() => {
    if (!sortBySubcategories || !subcategories.length) return subcategories;

    return [...subcategories].sort((a, b) => {
      const result = compareValues(
        a[sortBySubcategories],
        b[sortBySubcategories],
      );
      return sortDirection === "asc" ? result : -result;
    });
  }, [subcategories, sortBySubcategories, sortDirection]);

  return {
    sortBySubcategories,
    sortDirection,
    handleSort,
    sortedSubcategories,
  };
}
