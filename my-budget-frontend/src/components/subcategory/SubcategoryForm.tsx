import { memo, useState, useEffect } from "react";
import { SubcategoryFormProps } from "../../types";
import { Button, FormField, Input, Select } from "..";
import toast from "react-hot-toast";
import { Layers } from "lucide-react";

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
      <form className="space-y-6 max-w-sm mx-auto" onSubmit={handleSubmit}>
        <div className="flex items-center gap-3 mb-6">
          <div className="p-3 bg-indigo-50 rounded-2xl">
            <Layers className="text-indigo-600" size={24} />
          </div>
          <div>
            <h2 className="text-xl font-black text-gray-800">
              {initialData ? "Editar Subcategoria" : "Nova Subcategoria"}
            </h2>
            <p className="text-sm text-gray-400">
              {initialData
                ? "Altere os dados abaixo"
                : "Associe o nome a uma categoria principal"}
            </p>
          </div>
        </div>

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

        <FormField label="Categoria Principal" id="subcategory-category">
          <Select
            value={categoryId}
            onValueChange={setCategoryId}
            options={categoryOptions}
            placeholder="Selecione uma categoria..."
            disabled={isLoading}
          />
        </FormField>

        <Button
          type="submit"
          variant="primary"
          className="w-full mt-2 font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Subcategoria"}
        </Button>
      </form>
    );
  },
);

SubcategoryForm.displayName = "SubcategoryForm";
