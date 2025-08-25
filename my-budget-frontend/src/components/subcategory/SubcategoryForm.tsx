import { useState } from "react";
import { SubcategoryFormProps } from "../../types";

export function SubcategoryForm({
  initialData,
  onSubmit,
  categories,
  submitLabel = "Salvar Subcategoria",
}: Readonly<SubcategoryFormProps>) {
  const [name, setName] = useState(initialData?.name ?? "");
  const [categoryId, setCategoryId] = useState(initialData?.categoryId ?? "");

  function isValidForm() {
    return name;
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    if (!isValidForm()) {
      alert("Preencha todos os campos corretamente.");

      return;
    }

    onSubmit({ name, categoryId });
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
      <label className="col-span-6 flex flex-col">
        <span className="mb-1 font-semibold text-gray-700">Subcategoria:</span>
        <select
          value={categoryId}
          onChange={(e) => setCategoryId(e.target.value)}
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          required
        >
          <option value="">Selecione...</option>
          {categories.map((category) => (
            <option key={category.id} value={category.id}>
              {category.name}
            </option>
          ))}
        </select>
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
