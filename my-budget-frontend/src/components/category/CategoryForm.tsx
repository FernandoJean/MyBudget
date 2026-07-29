import { memo, useState, useEffect } from "react";
import { CategoryFormProps } from "../../types";
import { Button, FormField, Input } from "..";
import toast from "react-hot-toast";
import { Tag } from "lucide-react";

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
      <form className="space-y-6 max-w-sm mx-auto" onSubmit={handleSubmit}>
        <div className="flex items-center gap-3 mb-6">
          <div className="p-3 bg-purple-50 rounded-2xl">
            <Tag className="text-purple-600" size={24} />
          </div>
          <div>
            <h2 className="text-xl font-black text-gray-800">
              {initialData ? "Editar Categoria" : "Nova Categoria"}
            </h2>
            <p className="text-sm text-gray-400">
              {initialData
                ? "Altere os dados abaixo"
                : "Preencha o nome da nova categoria"}
            </p>
          </div>
        </div>

        <FormField label="Nome da Categoria" id="category-name">
          <Input
            id="category-name"
            className="h-10"
            value={name}
            onChange={(e) => setName(e.target.value)}
            required
            placeholder="Ex: Alimentação, Transporte..."
            disabled={isLoading}
          />
        </FormField>

        <Button
          type="submit"
          variant="primary"
          className="w-full mt-2 font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Categoria"}
        </Button>
      </form>
    );
  },
);

CategoryForm.displayName = "CategoryForm";
