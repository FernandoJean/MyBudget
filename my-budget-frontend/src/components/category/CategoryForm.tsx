import { memo, useState, useEffect } from "react";
import toast from "react-hot-toast";
import { CategoryFormProps } from "../../types";
import { Button, FormField, Input } from "..";

export const CategoryForm = memo(
  ({
    initialData,
    onSubmit,
    isLoading = false,
  }: Readonly<CategoryFormProps>) => {
    const [name, setName] = useState(initialData?.name ?? "");

    useEffect(() => {
      setName(initialData?.name ?? "");
    }, [initialData]);

    function handleSubmit(e: React.FormEvent) {
      e.preventDefault();
      if (isLoading) return;

      if (!name.trim()) {
        toast.error("O nome da categoria é obrigatório.");
        return;
      }

      onSubmit({ name: name.trim() });
    }

    return (
      <form className="space-y-5" onSubmit={handleSubmit}>
        <FormField label="Nome da Categoria" id="category-name">
          <Input
            id="category-name"
            className="h-10"
            value={name}
            onChange={(e) => setName(e.target.value)}
            required
            placeholder="Ex: Alimentação, Moradia, Transporte..."
            disabled={isLoading}
          />
        </FormField>

        <Button
          type="submit"
          variant="primary"
          className="w-full font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Categoria"}
        </Button>
      </form>
    );
  },
);

CategoryForm.displayName = "CategoryForm";
