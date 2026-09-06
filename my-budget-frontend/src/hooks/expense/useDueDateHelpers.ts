import { useCallback } from "react";
import dayjs from "dayjs";
import { PaymentStatus } from "../../enums";

export function useDueDateHelpers() {
  const getDaysUntil = useCallback((dueDate?: string | null): number | null => {
    if (!dueDate) return null;

    const today = dayjs().startOf("day");
    const due = dayjs(dueDate).startOf("day");

    return due.diff(today, "day");
  }, []);

  const getTooltip = useCallback(
    (
      dueDate?: string | null,
      paymentStatus?: PaymentStatus,
    ): string | undefined => {
      if (!dueDate || paymentStatus === PaymentStatus.Paid) return undefined;

      const diffInDays = getDaysUntil(dueDate);
      if (diffInDays === null) return undefined;

      if (diffInDays < 0) return "Despesa vencida";
      if (diffInDays <= 1)
        return `Vence ${diffInDays === 0 ? "hoje" : "amanhã"}`;
      if (diffInDays <= 3) return `Vence em ${diffInDays} dias`;

      return "Vencimento futuro";
    },
    [getDaysUntil],
  );

  const getColorClass = useCallback(
    (dueDate?: string | null, paymentStatus?: PaymentStatus): string => {
      if (!dueDate || paymentStatus === PaymentStatus.Paid) return "";

      const diffInDays = getDaysUntil(dueDate);
      if (diffInDays === null) return "";

      if (diffInDays < 0) return "bg-purple-200 text-purple-900 font-semibold";
      if (diffInDays <= 1) return "bg-red-200 text-red-900 font-semibold";
      if (diffInDays <= 3) return "bg-yellow-200 text-yellow-900 font-semibold";

      return "";
    },
    [getDaysUntil],
  );

  return {
    getTooltip,
    getColorClass,
    getDaysUntil,
  };
}
