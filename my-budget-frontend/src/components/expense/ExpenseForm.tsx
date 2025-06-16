import { useState } from "react";
import { PaymentStatus } from "../../enums";
import { ExpenseInput } from "../../types";

interface ExpenseFormProps {
  readonly initialData?: Readonly<ExpenseInput>;
  readonly onSubmit: (expense: ExpenseInput) => void;
  readonly subcategories: ReadonlyArray<{ id: string; name: string }>;
}

export function ExpenseForm({
  initialData,
  onSubmit,
  subcategories,
}: ExpenseFormProps) {
  const [date, setDate] = useState(initialData?.date ?? "");
  const [amount, setAmount] = useState(initialData?.amount ?? 0);
  const [description, setDescription] = useState(
    initialData?.description ?? ""
  );
  const [paymentStatus, setPaymentStatus] = useState<PaymentStatus>(
    initialData?.paymentStatus ?? PaymentStatus.Unpaid
  );
  const [subCategoryId, setSubCategoryId] = useState(
    initialData?.subCategoryId ?? ""
  );
  const [observation, setObservation] = useState<string | null>(
    initialData?.observation ?? ""
  );

  function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    if (!date || amount <= 0 || !description || !subCategoryId) {
      alert("Por favor, preencha todos os campos corretamente.");
      return;
    }
    onSubmit({
      date,
      amount,
      description,
      paymentStatus,
      subCategoryId,
      observation:
        observation && observation.trim() !== "" ? observation : null,
    });
  }

  return (
    <form
      className="grid grid-cols-12 gap-4 max-w-2xl mx-auto p-4"
      onSubmit={handleSubmit}
    >
      <label className="col-span-6 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">Data:</span>
        <input
          type="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          required
        />
      </label>

      <label className="col-span-6 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">Valor:</span>
        <input
          type="number"
          min="0.01"
          step="0.01"
          value={amount}
          onChange={(e) => setAmount(parseFloat(e.target.value))}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          required
        />
      </label>

      <label className="col-span-12 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">Descrição:</span>
        <input
          type="text"
          maxLength={255}
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          required
        />
      </label>

      <label className="col-span-6 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">
          Status do Pagamento:
        </span>
        <select
          value={paymentStatus}
          onChange={(e) => setPaymentStatus(e.target.value as PaymentStatus)}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
        >
          <option value={PaymentStatus.Unpaid}>Não pago</option>
          <option value={PaymentStatus.Paid}>Pago</option>
        </select>
      </label>

      <label className="col-span-6 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">Subcategoria:</span>
        <select
          value={subCategoryId}
          onChange={(e) => setSubCategoryId(e.target.value)}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          required
        >
          <option value="">Selecione...</option>
          {subcategories.map((sub) => (
            <option key={sub.id} value={sub.id}>
              {sub.name}
            </option>
          ))}
        </select>
      </label>

      <label className="col-span-12 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">
          Observação (opcional):
        </span>
        <textarea
          placeholder="Digite alguma observação se quiser..."
          value={observation ?? ""}
          onChange={(e) => setObservation(e.target.value)}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          rows={3}
        />
      </label>

      <button
        type="submit"
        className="col-span-12 bg-gray-800 text-white py-2 mt-4 rounded hover:bg-gray-700 transition"
      >
        Salvar Despesa
      </button>
    </form>
  );
}
