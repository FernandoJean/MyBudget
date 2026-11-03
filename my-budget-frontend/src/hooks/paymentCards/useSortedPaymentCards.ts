import { useCallback, useMemo, useState } from "react";
import { PaymentCard, SortByPaymentCards, SortDirection } from "../../types";

function compareValues(
  a: PaymentCard[SortByPaymentCards],
  b: PaymentCard[SortByPaymentCards],
  key: SortByPaymentCards,
): number {
  if (a == null && b == null) return 0;
  if (a == null) return 1;
  if (b == null) return -1;

  if (key === "isActive") {
    // Ordena booleanos (true/false) extraídos em statements independentes
    if (a === b) {
      return 0;
    }
    if (a) {
      return -1;
    }
    return 1;
  }

  if (typeof a === "string" && typeof b === "string") {
    return a.localeCompare(b, "pt-BR", { sensitivity: "base" });
  }

  return Number(a) - Number(b);
}

export function useSortedPaymentCards(paymentCards: PaymentCard[]) {
  const [sortByPaymentCards, setSortByPaymentCards] =
    useState<SortByPaymentCards | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback((column: SortByPaymentCards) => {
    setSortByPaymentCards((currentColumn) => {
      if (currentColumn === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
        return currentColumn;
      }
      setSortDirection("asc");
      return column;
    });
  }, []);

  const sortedPaymentCards = useMemo(() => {
    if (!sortByPaymentCards || !paymentCards.length) return paymentCards;

    return [...paymentCards].sort((a, b) => {
      const result = compareValues(
        a[sortByPaymentCards],
        b[sortByPaymentCards],
        sortByPaymentCards,
      );
      return sortDirection === "asc" ? result : -result;
    });
  }, [paymentCards, sortByPaymentCards, sortDirection]);

  return { sortByPaymentCards, sortDirection, handleSort, sortedPaymentCards };
}
