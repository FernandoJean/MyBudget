import { useState, useEffect } from "react";
import { AppLayout } from "../components/layout/AppLayout";
import toast from "react-hot-toast";
import { Subcategory, SubcategoryInput } from "../types";
import {
  useCategories,
  useSubcategories,
  useUpdateSubcategory,
} from "../hooks";
import { useCreateSubcategory } from "../hooks/subcategory/useCreateSubcategories";
import { SubcategoryTable } from "../components/subcategory/SubcategoryTable";
import { SubcategoryForm } from "../components/subcategory/SubcategoryForm";

export function SubcategoriesPage() {
  const {
    handleCreateSubcategory,
    loading: createLoading,
    error: createError,
  } = useCreateSubcategory();

  const [reloadTrigger, setReloadTrigger] = useState(0);

  const {
    subcategories,
    loading: loadingSubcategories,
    error: errorSubcategories,
  } = useSubcategories({ reloadTrigger });

  const { categories, error: errorCategories } = useCategories({
    reloadTrigger,
  });

  const [editingSubcategory, setEditingSubcategory] =
    useState<Subcategory | null>(null);
  const { handleUpdateSubcategory } = useUpdateSubcategory();
  const [isModalOpen, setIsModalOpen] = useState(false);

  function openEditModal(subcategory: Subcategory) {
    setEditingSubcategory(subcategory);
    setIsModalOpen(true);
  }

  async function handleSaveSubcategory(subcategory: SubcategoryInput) {
    if (editingSubcategory) {
      await handleUpdateSubcategory(editingSubcategory.id, subcategory);
      toast.success("Subcategoria atualizada com sucesso!");
    } else {
      const result = await handleCreateSubcategory(subcategory);

      if (!result) {
        toast.error("Erro ao salvar subcategoria!");
        return;
      }
      toast.success("Subcategoria salva com sucesso!");
    }

    setIsModalOpen(false);
    setEditingSubcategory(null);
    reloadSubcategories();
  }

  function reloadSubcategories() {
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

  if (errorCategories) {
    return (
      <p className="text-red-600">
        Erro ao carregar categorias: {errorCategories}
      </p>
    );
  }

  return (
    <AppLayout>
      <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
        {createLoading && (
          <p className="mb-4 text-gray-500">Salvando subcategoria...</p>
        )}
        {createError && (
          <p className="mb-4 text-red-600">Erro: {createError}</p>
        )}

        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <div className="flex items-center justify-center gap-3 bg-gray-200 rounded-xl shadow-sm p-4 mb-6">
            <h2 className="text-gray-900 text-3xl font-semibold select-none">
              Minhas Subcategorias
            </h2>
          </div>

          <div className="flex justify-between mb-6 items-center">
            <button
              onClick={() => {
                setEditingSubcategory(null);
                setIsModalOpen(true);
              }}
              className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
            >
              Adicionar Subcategoria
            </button>
          </div>
          <div className="mt-6 overflow-visible">
            {loadingSubcategories && (
              <p className="text-gray-600 italic">
                Carregando subcategorias...
              </p>
            )}
            {errorSubcategories && (
              <p className="text-red-600 font-semibold">{errorSubcategories}</p>
            )}
            {!loadingSubcategories && !errorSubcategories && (
              <SubcategoryTable
                subcategories={subcategories}
                onReload={reloadSubcategories}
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
                  {editingSubcategory
                    ? "Editar Subcategoria"
                    : "Adicionar Subcategoria"}
                </h3>

                <SubcategoryForm
                  onSubmit={handleSaveSubcategory}
                  categories={categories}
                  initialData={editingSubcategory ?? undefined}
                />
              </div>
            </div>
          )}
        </div>
      </div>
    </AppLayout>
  );
}
