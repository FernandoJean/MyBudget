import { memo, useState, useEffect } from "react";
import toast from "react-hot-toast";
import { SubcategoryFormProps } from "../../types";
import { Button, FormField, Input, Select } from "..";

export const SubcategoryForm = memo(
  ({
    initialData,
    onSubmit,
    categories,
    isLoading = false,
  }: Readonly<SubcategoryFormProps>) => {
    const [name, setName] = useState(initialData?.name ?? "");
    const [categoryId, setCategoryId] = useState(initialData?.categoryId ?? "");

    useEffect(() => {
      setName(initialData?.name ?? "");
      setCategoryId(initialData?.categoryId ?? "");
    }, [initialData]);

    function handleSubmit(e: React.FormEvent) {
      e.preventDefault();
      if (isLoading) return;

      if (!name.trim()) {
        toast.error("O nome da subcategoria é obrigatório.");
        return;
      }

      if (!categoryId) {
        toast.error("Selecione uma categoria pai.");
        return;
      }

      onSubmit({ name: name.trim(), categoryId });
    }

    const categoryOptions = categories.map((category) => ({
      value: category.id,
      label: category.name,
    }));

    return (
      <form className="space-y-5" onSubmit={handleSubmit}>
        <FormField label="Nome da Subcategoria" id="subcategory-name">
          <Input
            id="subcategory-name"
            className="h-10"
            value={name}
            onChange={(e) => setName(e.target.value)}
            required
            placeholder="Ex: Mercado, Combustível..."
            disabled={isLoading}
          />
        </FormField>

        <div className="relative z-20">
          <FormField label="Categoria Principal" id="subcategory-category">
            <Select
              value={categoryId}
              onValueChange={setCategoryId}
              options={categoryOptions}
              placeholder="Selecione uma categoria..."
              disabled={isLoading}
            />
          </FormField>
        </div>

        <Button
          type="submit"
          variant="primary"
          className="w-full font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Subcategoria"}
        </Button>
      </form>
    );
  },
);

SubcategoryForm.displayName = "SubcategoryForm";
