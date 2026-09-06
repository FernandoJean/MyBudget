import { useCallback, useMemo, useState } from "react";

const currencyFormatter = new Intl.NumberFormat("pt-BR", {
  style: "currency",
  currency: "BRL",
});

export function useCurrencyInput(initialValue = 0) {
  const [rawCents, setRawCents] = useState<number>(() =>
    Math.round((initialValue || 0) * 100),
  );

  const numericValue = useMemo(() => rawCents / 100, [rawCents]);

  const formattedValue = useMemo(
    () => currencyFormatter.format(numericValue),
    [numericValue],
  );

  const handleChange = useCallback((e: React.ChangeEvent<HTMLInputElement>) => {
    const digitsOnly = e.target.value.replace(/\D/g, "");
    const cents = Number(digitsOnly) || 0;
    setRawCents(cents);
  }, []);

  const setValue = useCallback((value: number) => {
    setRawCents(Math.round((value || 0) * 100));
  }, []);

  return {
    value: formattedValue,
    numericValue,
    onChange: handleChange,
    setValue,
  };
}
