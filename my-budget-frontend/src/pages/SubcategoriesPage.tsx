import { useState, useCallback } from "react";
import { Layers, Plus } from "lucide-react";
import toast from "react-hot-toast";
import { Modal } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { SubcategoryForm } from "../components/subcategory/SubcategoryForm";
import { SubcategoryTable } from "../components/subcategory/SubcategoryTable";
import { Subcategory, SubcategoryInput } from "../types";
import {
  useCategories,
  useErrorToast,
  useEscKey,
  useSubcategories,
  useUpdateSubcategory,
} from "../hooks";
import { useCreateSubcategory } from "../hooks/subcategory/useCreateSubcategories";

type ModalType = "create" | "edit" | null;

interface ModalState {
  type: ModalType;
  subcategory: Subcategory | null;
}

export function SubcategoriesPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [modalState, setModalState] = useState<ModalState>({
    type: null,
    subcategory: null,
  });

  const {
    createSubcategory,
    isLoading: isCreating,
    error: createError,
  } = useCreateSubcategory();

  const {
    updateSubcategory,
    isLoading: isUpdating,
    error: updateError,
  } = useUpdateSubcategory();

  const {
    subcategories,
    isLoading: loadingSubcategories,
    error: errorSubcategories,
  } = useSubcategories({ reloadTrigger });

  const { categories, error: errorCategories } = useCategories({
    reloadTrigger,
  });

  const reloadSubcategories = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  const closeModal = useCallback(() => {
    setModalState({ type: null, subcategory: null });
  }, []);

  const openCreateModal = useCallback(() => {
    setModalState({ type: "create", subcategory: null });
  }, []);

  const openEditModal = useCallback((subcategory: Subcategory) => {
    setModalState({ type: "edit", subcategory });
  }, []);

  async function handleSaveSubcategory(data: SubcategoryInput) {
    if (modalState.type === "edit" && modalState.subcategory) {
      const success = await updateSubcategory(modalState.subcategory.id, data);
      if (success !== false) {
        toast.success("Subcategoria atualizada com sucesso!");
        closeModal();
        reloadSubcategories();
      }
    } else if (modalState.type === "create") {
      const result = await createSubcategory(data);
      if (result) {
        toast.success("Subcategoria criada com sucesso!");
        closeModal();
        reloadSubcategories();
      } else {
        toast.error("Erro ao salvar subcategoria!");
      }
    }
  }

  useEscKey(closeModal, modalState.type !== null);
  useErrorToast(createError);
  useErrorToast(updateError);

  const isFormLoading = isCreating || isUpdating;

  const renderMainContent = () => {
    if (loadingSubcategories) {
      return (
        <div className="flex flex-col items-center justify-center py-16 bg-white rounded-xl border border-gray-200/80 shadow-sm">
          <div className="w-8 h-8 border-3 border-indigo-600 border-t-transparent rounded-full animate-spin" />
          <p className="text-sm font-medium text-gray-500 mt-3">
            Carregando subcategorias...
          </p>
        </div>
      );
    }

    if (errorSubcategories || errorCategories) {
      return (
        <div className="p-4 rounded-xl bg-red-50 border border-red-200 text-red-700 text-sm font-medium">
          {errorSubcategories || errorCategories}
        </div>
      );
    }

    return (
      <SubcategoryTable
        subcategories={subcategories}
        onReload={reloadSubcategories}
        onEdit={openEditModal}
      />
    );
  };

  return (
    <AppLayout>
      <div className="max-w-6xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        {/* Cabeçalho */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-2xl font-bold text-gray-900 tracking-tight sm:text-3xl">
              Subcategorias
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Gerencie as subcategorias associadas às suas categorias
              financeiras.
            </p>
          </div>

          <button
            type="button"
            onClick={openCreateModal}
            className="inline-flex items-center justify-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium px-4 py-2.5 rounded-xl shadow-sm hover:shadow transition-all duration-200 active:scale-[0.98]"
          >
            <Plus size={20} />
            Nova Subcategoria
          </button>
        </div>

        {renderMainContent()}

        <Modal
          isOpen={modalState.type === "create" || modalState.type === "edit"}
          onClose={closeModal}
          title={
            modalState.type === "edit"
              ? "Editar Subcategoria"
              : "Nova Subcategoria"
          }
          description="Associe a subcategoria a uma categoria principal"
          icon={<Layers size={20} />}
        >
          <SubcategoryForm
            onSubmit={handleSaveSubcategory}
            categories={categories}
            initialData={modalState.subcategory ?? undefined}
            isLoading={isFormLoading}
          />
        </Modal>
      </div>
    </AppLayout>
  );
}
