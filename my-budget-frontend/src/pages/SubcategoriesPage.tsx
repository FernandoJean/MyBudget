import { useState, useCallback } from "react";
import { AppLayout } from "../components/layout/AppLayout";
import toast from "react-hot-toast";
import { Subcategory, SubcategoryInput } from "../types";
import {
  useCategories,
  useEscKey,
  useSubcategories,
  useUpdateSubcategory,
} from "../hooks";
import { useCreateSubcategory } from "../hooks/subcategory/useCreateSubcategories";
import { SubcategoryTable } from "../components/subcategory/SubcategoryTable";
import { SubcategoryForm } from "../components/subcategory/SubcategoryForm";
import { Modal } from "../components";

export function SubcategoriesPage() {
  const {
    handleCreateSubcategory,
    loading: createLoading,
    error: createError,
  } = useCreateSubcategory();

  const { handleUpdateSubcategory } = useUpdateSubcategory();

  const [reloadTrigger, setReloadTrigger] = useState(0);

  const {
    subcategories,
    loading: loadingSubcategories,
    error: errorSubcategories,
  } = useSubcategories({ reloadTrigger });

  const { categories, error: errorCategories } = useCategories({
    reloadTrigger,
  });

  const [modal, setModal] = useState<{
    open: boolean;
    subcategory: Subcategory | null;
  }>({
    open: false,
    subcategory: null,
  });

  const openNewSubcategoryModal = useCallback(() => {
    setModal({ open: true, subcategory: null });
  }, []);

  const openEditModal = useCallback((subcategory: Subcategory) => {
    setModal({ open: true, subcategory });
  }, []);

  const closeModal = useCallback(() => {
    setModal({ open: false, subcategory: null });
  }, []);

  async function handleCreate(subcategory: SubcategoryInput) {
    const result = await handleCreateSubcategory(subcategory);

    if (!result) {
      toast.error("Erro ao salvar subcategoria!");
      return;
    }

    toast.success("Subcategoria salva com sucesso!");
  }

  async function handleUpdate(subcategory: SubcategoryInput) {
    if (!modal.subcategory) return;

    await handleUpdateSubcategory(modal.subcategory.id, subcategory);
    toast.success("Subcategoria atualizada com sucesso!");
  }

  async function handleSaveSubcategory(subcategory: SubcategoryInput) {
    if (modal.subcategory) {
      await handleUpdate(subcategory);
    } else {
      await handleCreate(subcategory);
    }

    closeModal();
    reloadSubcategories();
  }

  const reloadSubcategories = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  useEscKey(closeModal, modal.open);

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
              onClick={openNewSubcategoryModal}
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

          <Modal
            isOpen={modal.open}
            onClose={closeModal}
            title={
              modal.subcategory
                ? "Editar Subcategoria"
                : "Adicionar Subcategoria"
            }
          >
            <SubcategoryForm
              onSubmit={handleSaveSubcategory}
              categories={categories}
              initialData={modal.subcategory ?? undefined}
            />
          </Modal>
        </div>
      </div>
    </AppLayout>
  );
}
