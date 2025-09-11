import { useState } from "react";
import { CategoryFormProps } from "../../types";
import { Button, FormField, Input } from "..";

export function CategoryForm({
  initialData,
  onSubmit,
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
      <FormField label="Nome" id="category-name">
        <Input
          id="category-name"
          value={name}
          onChange={(e) => setName(e.target.value)}
          required
        />
      </FormField>

      <Button type="submit" variant="primary">
        Salvar Categoria
      </Button>
    </form>
  );
}
