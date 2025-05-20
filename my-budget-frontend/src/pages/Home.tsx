import { useState } from "react";
import { ExpenseForm } from "../components/ExpenseForm";
import { useCreateExpense } from "../hooks/useCreateExpense";
import { ExpenseInput } from "../types/Expense";

export function Home() {
  const { submitExpense, loading, error } = useCreateExpense();
  const [success, setSuccess] = useState(false);

  const subcategories = [
    { id: "b2ff2217-5693-4611-913f-e017cca652a0", name: "Alimentação" },
    { id: "b2ff2217-5693-4611-913f-e017cca652a0", name: "Transporte" },
  ];

  async function handleAddExpense(expense: ExpenseInput) {
    const result = await submitExpense(expense);
    if (result) {
      setSuccess(true);
    }
  }

  if (loading) return <p>Carregando...</p>;

  return (
    <div className="min-h-screen bg-white flex flex-col items-center p-8">
      <h1 className="text-4xl font-bold mb-8 text-center text-indigo-600">
        Home - Minhas Despesas
      </h1>

      {loading && <p className="mb-4 text-gray-500">Salvando despesa...</p>}
      {error && <p className="mb-4 text-red-600">Erro: {error}</p>}

      <ExpenseForm subcategories={subcategories} onSubmit={handleAddExpense} />

      {success && (
        <p className="mt-4 text-green-600 font-semibold">
          ✅ Despesa salva com sucesso!
        </p>
      )}
    </div>
  );
}
