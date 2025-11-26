import { useState } from "react";

export function useCurrencyInput(initialValue = 0) {
  const [raw, setRaw] = useState(() => Math.round(initialValue * 100));

  function format(value: number) {
    return value.toLocaleString("pt-BR", {
      style: "currency",
      currency: "BRL",
    });
  }

  function handleChange(e: React.ChangeEvent<HTMLInputElement>) {
    const numbers = e.target.value.replace(/\D/g, "");

    const cents = Number(numbers);
    setRaw(cents);

    e.target.value = format(cents / 100);
  }

  return {
    value: format(raw / 100),
    numericValue: raw / 100,
    onChange: handleChange,
  };
}
