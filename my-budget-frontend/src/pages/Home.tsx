import { useState } from "react";
import { ExpenseForm } from "../components/ExpenseForm";
import { useCreateExpense } from "../hooks/useCreateExpense";
import { ExpenseInput } from "../types/Expense";
import { useSubCategories } from "../hooks/useSubCategories";

export function Home() {
 const { submitExpense, loading: loadingSubmit, error: errorSubmit } = useCreateExpense();
  const { subCategories, loading: loadingSubs, error: errorSubs } = useSubCategories();
  const [success, setSuccess] = useState(false);

  async function handleAddExpense(expense: ExpenseInput) {
    const result = await submitExpense(expense);
    if (result) {
      setSuccess(true);
    }
  }

  if (loadingSubs) return <p>Carregando subcategorias...</p>;
  if (errorSubs) return <p className="text-red-600">Erro ao carregar subcategorias: {errorSubs}</p>;

  return (
    <div className="min-h-screen bg-white flex flex-col items-center p-8">
      <h1 className="text-4xl font-bold mb-8 text-center text-indigo-600">
        Home - Minhas Despesas
      </h1>

      {/* Mensagem enquanto salva despesa */}
      {loadingSubmit && <p className="mb-4 text-gray-500">Salvando despesa...</p>}

      {/* Erro ao salvar despesa */}
      {errorSubmit && <p className="mb-4 text-red-600">Erro: {errorSubmit}</p>}

      {/* Formulário passa as subcategorias vindas do hook */}
      <ExpenseForm subcategories={subCategories} onSubmit={handleAddExpense} />

      {/* Mensagem de sucesso */}
      {success && (
        <p className="mt-4 text-green-600 font-semibold">
          ✅ Despesa salva com sucesso!
        </p>
      )}
    </div>
  );
}
