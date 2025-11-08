import { useState } from "react";
import { IncomeFormProps } from "../../types";
import { Button, FormField, Input } from "..";

function formatDateInput(date?: string | Date) {
  if (!date) return "";
  return typeof date === "string"
    ? date.split("T")[0]
    : new Date(date).toISOString().split("T")[0];
}

export function IncomeForm({
  initialData,
  onSubmit,
}: Readonly<IncomeFormProps>) {
  const [description, setDescription] = useState(
    initialData?.description ?? ""
  );
  const [amount, setAmount] = useState(initialData?.amount ?? 0);
  const [date, setDate] = useState(formatDateInput(initialData?.date));

  function isValidForm() {
    return description && amount > 0 && date;
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!isValidForm()) {
      alert("Preencha todos os campos corretamente.");
      return;
    }
    onSubmit({ description, amount, date });
  }

  return (
    <form className="space-y-4 max-w-2xl mx-auto p-4" onSubmit={handleSubmit}>
      <FormField label="Descrição" id="income-description">
        <Input
          id="income-description"
          type="text"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          required
        />
      </FormField>

      <FormField label="Valor" id="income-amount">
        <Input
          id="income-amount"
          type="number"
          step="any"
          value={amount}
          onChange={(e) => setAmount(Number.parseFloat(e.target.value))}
          required
        />
      </FormField>

      <FormField label="Data" id="income-date">
        <Input
          id="income-date"
          type="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          required
        />
      </FormField>

      <Button type="submit" variant="primary">
        Salvar Receita
      </Button>
    </form>
  );
}
