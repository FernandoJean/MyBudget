import { useState } from "react";
import { SubcategoryFormProps } from "../../types";
import { Button, FormField, Input, Select } from "..";

export function SubcategoryForm({
  initialData,
  onSubmit,
  categories,
}: Readonly<SubcategoryFormProps>) {
  const [name, setName] = useState(initialData?.name ?? "");
  const [categoryId, setCategoryId] = useState(initialData?.categoryId ?? "");

  function isValidForm() {
    return name && categoryId;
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
    <form className="space-y-4 max-w-2xl mx-auto p-4" onSubmit={handleSubmit}>
      <FormField label="Nome" id="subcategory-name">
        <Input
          id="subcategory-name"
          type="text"
          value={name}
          onChange={(e) => setName(e.target.value)}
          required
        />
      </FormField>

      <FormField label="Categoria" id="subcategory-category">
        <Select
          id="subcategory-category"
          value={categoryId}
          onChange={(e) => setCategoryId(e.target.value)}
          required
        >
          <option value="">Selecione...</option>
          {categories.map((category) => (
            <option key={category.id} value={category.id}>
              {category.name}
            </option>
          ))}
        </Select>
      </FormField>

      <Button type="submit" variant="primary">
        Salvar Subcategoria
      </Button>
    </form>
  );
}
