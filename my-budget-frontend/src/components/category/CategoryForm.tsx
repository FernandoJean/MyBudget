import { useState } from "react";
import { CategoryFormProps } from "../../types";

export function CategoryForm({
  initialData,
  onSubmit,
  submitLabel = "Salvar Categoria",
}: Readonly<CategoryFormProps>) {
  const [name, setName] = useState(initialData?.name ?? "");

  function isValidForm() {
    return name;
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    if (!isValidForm()) {
      alert("Preencha todos os campos corretamente.");
      return;
    }
    onSubmit({ name });
  }

  return (
    <form className="space-y-4" onSubmit={handleSubmit}>
      <label className="block text-gray-700 font-semibold mb-1">
        <span className="mb-1 font-semibold text-gray-700">Nome:</span>
        <input
          type="text"
          className="w-full border border-gray-300 rounded p-2"
          value={name}
          onChange={(e) => setName(e.target.value)}
          required
        />
      </label>

      <button
        type="submit"
        className="bg-gray-800 text-white px-4 py-2 mt-4 rounded hover:bg-gray-700 transition"
      >
        {submitLabel}
      </button>
    </form>
  );
}
