// Instâncias estáticas reutilizadas em memória para performance
const currencyFormatter = new Intl.NumberFormat("pt-BR", {
  style: "currency",
  currency: "BRL",
});

const dateFormatter = new Intl.DateTimeFormat("pt-BR", {
  day: "2-digit",
  month: "2-digit",
  year: "numeric",
  timeZone: "UTC",
});

export const formatCurrency = (value: number): string => {
  if (typeof value !== "number" || Number.isNaN(value)) {
    return "R$ 0,00";
  }
  return currencyFormatter.format(value);
};

export const formatDate = (date?: string | Date | null): string => {
  if (!date) return "";

  try {
    let d: Date;

    if (typeof date === "string") {
      if (/^\d{4}-\d{2}-\d{2}$/.test(date)) {
        d = new Date(`${date}T00:00:00Z`);
      } else {
        d = new Date(date);
      }
    } else {
      d = date;
    }

    if (Number.isNaN(d.getTime())) return "";

    return dateFormatter.format(d);
  } catch {
    return "";
  }
};

export const formatDateForInput = (date?: string | Date | null): string => {
  if (!date) return "";

  try {
    const d = typeof date === "string" ? new Date(date) : date;
    if (Number.isNaN(d.getTime())) return "";

    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, "0");
    const day = String(d.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
  } catch {
    return "";
  }
};

export const getTodayISO = (): string => {
  const today = new Date();
  const year = today.getFullYear();
  const month = String(today.getMonth() + 1).padStart(2, "0");
  const day = String(today.getDate()).padStart(2, "0");

  return `${year}-${month}-${day}`;
};