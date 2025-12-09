import { PaymentStatus } from "../../enums";

export function useDueDateHelpers() {
  const MS_PER_DAY = 1000 * 60 * 60 * 24;

  function getDaysUntil(dueDate?: string | null) {
    if (!dueDate) return null;

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const due = new Date(dueDate);
    due.setHours(0, 0, 0, 0);

    return Math.floor((due.getTime() - today.getTime()) / MS_PER_DAY);
  }

  function getTooltip(dueDate?: string | null, paymentStatus?: PaymentStatus) {
    if (!dueDate || paymentStatus === PaymentStatus.Paid) return;

    const diffInDays = getDaysUntil(dueDate)!;

    if (diffInDays < 0) return "Despesa vencida";
    if (diffInDays <= 1)
      return "Vence " + (diffInDays == 0 ? "hoje" : "amanhã");
    if (diffInDays <= 3) return "Vence em " + diffInDays + " dias";

    return "Vencimento futuro";
  }

  function getColorClass(
    dueDate?: string | null,
    paymentStatus?: PaymentStatus
  ) {
    if (!dueDate) return "";
    if (paymentStatus === PaymentStatus.Paid) return "";

    const diffInDays = getDaysUntil(dueDate)!;

    if (diffInDays < 0) return "bg-purple-200 text-purple-900 font-semibold";
    if (diffInDays <= 1) return "bg-red-200 text-red-900 font-semibold";
    if (diffInDays <= 3) return "bg-yellow-200 text-yellow-900 font-semibold";

    return "";
  }

  return {
    getTooltip,
    getColorClass,
    getDaysUntil,
  };
}
