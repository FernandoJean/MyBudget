import { useState, useCallback } from "react";
import { CategoryForm, CategoryTable, Modal } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import toast from "react-hot-toast";
import { Category, CategoryInput } from "../types";
import {
  useCategories,
  useCreateCategory,
  useEscKey,
  useUpdateCategory,
} from "../hooks";

export function CategoriesPage() {
  const {
    handleCreateCategory,
    loading: createLoading,
    error: createError,
  } = useCreateCategory();
  
  const { handleUpdateCategory } = useUpdateCategory();

  const [reloadTrigger, setReloadTrigger] = useState(0);

  const {
    categories,
    loading: loadingCategories,
    error: errorCategories,
  } = useCategories({ reloadTrigger });

  const [modal, setModal] = useState<{
    open: boolean;
    category: Category | null;
  }>({
    open: false,
    category: null,
  });

  const openNewCategoryModal = useCallback(() => {
    setModal({ open: true, category: null });
  }, []);

  const openEditModal = useCallback((category: Category) => {
    setModal({ open: true, category });
  }, []);

  const closeModal = useCallback(() => {
    setModal({ open: false, category: null });
  }, []);

  async function handleCreate(category: CategoryInput) {
    const result = await handleCreateCategory(category);

    if (!result) {
      toast.error("Erro ao salvar categoria!");
      return;
    }

    toast.success("Categoria salva com sucesso!");
  }

  async function handleUpdate(category: CategoryInput) {
    if (!modal.category) return;

    await handleUpdateCategory(modal.category.id, category);
    toast.success("Categoria atualizada com sucesso!");
  }

  async function handleSaveCategory(category: CategoryInput) {
    if (modal.category) {
      await handleUpdate(category);
    } else {
      await handleCreate(category);
    }

    closeModal();
    reloadCategories();
  }

  const reloadCategories = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  useEscKey(closeModal, modal.open);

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
              onClick={openNewCategoryModal}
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

          <Modal
            isOpen={modal.open}
            onClose={closeModal}
            title={modal.category ? "Editar Categoria" : "Adicionar Categoria"}
          >
            <CategoryForm
              onSubmit={handleSaveCategory}
              initialData={modal.category ?? undefined}
            />
          </Modal>
        </div>
      </div>
    </AppLayout>
  );
}
