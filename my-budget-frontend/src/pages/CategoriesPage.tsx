import { useState, useEffect } from "react";
import { CategoryForm, CategoryTable } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import toast from "react-hot-toast";
import { Category, CategoryInput } from "../types";
import { useCategories, useCreateCategory, useUpdateCategory } from "../hooks";

export function CategoriesPage() {
  const {
    handleCreateCategory,
    loading: createLoading,
    error: createError,
  } = useCreateCategory();

  const [reloadTrigger, setReloadTrigger] = useState(0);

  const {
    categories,
    loading: loadingCategories,
    error: errorCategories,
  } = useCategories({ reloadTrigger });

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingCategory, setEditingCategory] = useState<Category | null>(null);
  const { handleUpdateCategory } = useUpdateCategory();

  function openEditModal(category: Category) {
    setEditingCategory(category);
    setIsModalOpen(true);
  }

  async function handleSaveCategory(category: CategoryInput) {
    if (editingCategory) {
      await handleUpdateCategory(editingCategory.id, category);
      toast.success("Categoria atualizada com sucesso!");
    } else {
      const result = await handleCreateCategory(category);

      if (!result) {
        toast.error("Erro ao salvar categoria!");
        return;
      }
      toast.success("Categoria salva com sucesso!");
    }

    setIsModalOpen(false);
    setEditingCategory(null);
    reloadCategories();
  }

  function reloadCategories() {
    setReloadTrigger((prev) => prev + 1);
  }

  useEffect(() => {
    function handleEsc(e: KeyboardEvent) {
      if (e.key === "Escape") {
        setIsModalOpen(false);
      }
    }
    if (isModalOpen) {
      document.addEventListener("keydown", handleEsc);
    }
    return () => document.removeEventListener("keydown", handleEsc);
  }, [isModalOpen]);

  return (
    <AppLayout>
      <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
        {createLoading && (
          <p className="mb-4 text-gray-500">Salvando categoria...</p>
        )}
        {createError && (
          <p className="mb-4 text-red-600">Erro: {createError}</p>
        )}

        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <div className="flex items-center justify-center gap-3 bg-gray-200 rounded-xl shadow-sm p-4 mb-6">
            <h2 className="text-gray-900 text-3xl font-semibold select-none">
              Minhas Categorias
            </h2>
          </div>

          <div className="flex justify-between mb-6 items-center">
            <button
              onClick={() => {
                setEditingCategory(null);
                setIsModalOpen(true);
              }}
              className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
            >
              Adicionar Categoria
            </button>
          </div>
          <div className="mt-6 overflow-visible">
            {loadingCategories && (
              <p className="text-gray-600 italic">Carregando categorias...</p>
            )}
            {errorCategories && (
              <p className="text-red-600 font-semibold">{errorCategories}</p>
            )}
            {!loadingCategories && !errorCategories && (
              <CategoryTable
                categories={categories}
                onReload={reloadCategories}
                onEdit={openEditModal}
              />
            )}
          </div>

          {isModalOpen && (
            <div
              aria-hidden="true"
              className="fixed inset-0 bg-black/40 flex justify-center items-center z-50"
              onClick={() => setIsModalOpen(false)}
            >
              <div
                aria-hidden="true"
                className="bg-white rounded-lg p-6 max-w-3xl w-full relative"
                onClick={(e) => e.stopPropagation()}
              >
                <button
                  onClick={() => setIsModalOpen(false)}
                  className="absolute top-3 right-3 text-gray-600 hover:text-gray-900 text-xl font-bold"
                  aria-label="Fechar"
                >
                  &times;
                </button>

                <h3 className="text-2xl font-semibold mb-4 text-center">
                  {editingCategory ? "Editar Categoria" : "Adicionar Categoria"}
                </h3>

                <CategoryForm
                  onSubmit={handleSaveCategory}
                  initialData={editingCategory ?? undefined}
                />
              </div>
            </div>
          )}
        </div>
      </div>
    </AppLayout>
  );
}
