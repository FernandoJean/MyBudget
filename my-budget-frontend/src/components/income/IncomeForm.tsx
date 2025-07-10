import { useState } from "react";
import { IncomeFormProps } from "../../types";

function formatDateInput(date?: string | Date) {
  if (!date) return "";
  return typeof date === "string"
    ? date.split("T")[0]
    : new Date(date).toISOString().split("T")[0];
}

export function IncomeForm({
  onSubmit,
  loading = false,
  initialData,
  submitLabel = "Salvar Receita",
}: IncomeFormProps) {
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
    <form className="space-y-4" onSubmit={handleSubmit}>
      <label className="block text-gray-700 font-semibold mb-1">
        <span className="mb-1 font-semibold text-gray-700">Descrição:</span>
        <input
          type="text"
          className="w-full border border-gray-300 rounded p-2"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          required
        />
      </label>

      <label className="block text-gray-700 font-semibold mb-1">
        <span className="mb-1 font-semibold text-gray-700">Valor:</span>
        <input
          type="number"
          className="w-full border border-gray-300 rounded p-2"
          value={amount}
          onChange={(e) => setAmount(Number(e.target.value))}
          required
        />
      </label>

      <label className="block text-gray-700 font-semibold mb-1">
        <span className="mb-1 font-semibold text-gray-700">Data:</span>
        <input
          type="date"
          className="w-full border border-gray-300 rounded p-2"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          required
        />
      </label>

      <button
        type="submit"
        disabled={loading}
        className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
      >
        {loading ? "Salvando..." : submitLabel}
      </button>
    </form>
  );
}
