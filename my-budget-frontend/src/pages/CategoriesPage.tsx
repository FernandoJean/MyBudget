import { useState, useCallback } from "react";
import toast from "react-hot-toast";
import { CategoryForm, CategoryTable, Modal } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { Category, CategoryInput } from "../types";
import {
  useCategories,
  useCreateCategory,
  useErrorToast,
  useEscKey,
  useSubCategoriesByCategory,
  useUpdateCategory,
} from "../hooks";

type ModalType = "create" | "edit" | "view" | null;

interface ModalState {
  type: ModalType;
  category: Category | null;
}

export function CategoriesPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [modalState, setModalState] = useState<ModalState>({
    type: null,
    category: null,
  });

  const {
    createCategory,
    isLoading: isCreating,
    error: createError,
  } = useCreateCategory();

  const { updateCategory, isLoading: isUpdating } = useUpdateCategory();

  const {
    categories,
    isLoading: loadingCategories,
    error: errorCategories,
  } = useCategories({ reloadTrigger });

  const { subCategories, isLoading: subCategoriesLoading } =
    useSubCategoriesByCategory(
      modalState.type === "view" ? modalState.category?.id : undefined,
    );

  const reloadCategories = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  const closeModal = useCallback(() => {
    setModalState({ type: null, category: null });
  }, []);

  const openCreateModal = useCallback(() => {
    setModalState({ type: "create", category: null });
  }, []);

  const openEditModal = useCallback((category: Category) => {
    setModalState({ type: "edit", category });
  }, []);

  const openViewModal = useCallback((category: Category) => {
    setModalState({ type: "view", category });
  }, []);

  async function handleSaveCategory(data: CategoryInput) {
    if (modalState.type === "edit" && modalState.category) {
      const success = await updateCategory(modalState.category.id, data);
      if (success) {
        toast.success("Categoria atualizada com sucesso!");
        closeModal();
        reloadCategories();
      }
    } else if (modalState.type === "create") {
      const result = await createCategory(data);
      if (result) {
        toast.success("Categoria criada com sucesso!");
        closeModal();
        reloadCategories();
      }
    }
  }

  useEscKey(closeModal, modalState.type !== null);
  useErrorToast(createError);

  const isFormLoading = isCreating || isUpdating;

  const renderMainContent = () => {
    if (loadingCategories) {
      return (
        <div className="flex flex-col items-center justify-center py-16 bg-white rounded-xl border border-gray-200/80 shadow-sm">
          <div className="w-8 h-8 border-3 border-indigo-600 border-t-transparent rounded-full animate-spin" />
          <p className="text-sm font-medium text-gray-500 mt-3">
            Carregando categorias...
          </p>
        </div>
      );
    }

    if (errorCategories) {
      return (
        <div className="p-4 rounded-xl bg-red-50 border border-red-200 text-red-700 text-sm font-medium">
          {errorCategories}
        </div>
      );
    }

    return (
      <CategoryTable
        categories={categories}
        onReload={reloadCategories}
        onEdit={openEditModal}
        onView={openViewModal}
      />
    );
  };

  const renderSubCategoriesContent = () => {
    if (subCategoriesLoading) {
      return (
        <div className="flex items-center gap-2 py-4 text-sm text-gray-500">
          <div className="w-4 h-4 border-2 border-indigo-600 border-t-transparent rounded-full animate-spin" />
          Carregando subcategorias...
        </div>
      );
    }

    if (subCategories.length > 0) {
      return (
        <div className="flex flex-wrap gap-2 pt-1">
          {subCategories.map((s) => (
            <span
              key={s.id}
              className="inline-flex items-center px-3 py-1.5 rounded-lg text-sm font-medium bg-gray-50 text-gray-700 border border-gray-200/60"
            >
              {s.name}
            </span>
          ))}
        </div>
      );
    }

    return (
      <p className="text-sm text-gray-500 italic py-2">
        Nenhuma subcategoria vinculada.
      </p>
    );
  };

  return (
    <AppLayout>
      <div className="max-w-6xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-2xl font-bold text-gray-900 tracking-tight sm:text-3xl">
              Categorias
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Gerencie suas categorias financeiras e organize suas transações.
            </p>
          </div>

          <button
            type="button"
            onClick={openCreateModal}
            className="inline-flex items-center justify-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium px-4 py-2.5 rounded-xl shadow-sm hover:shadow transition-all duration-200 active:scale-[0.98]"
          >
            <svg
              className="w-5 h-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M12 4v16m8-8H4"
              />
            </svg>
            Nova Categoria
          </button>
        </div>

        {renderMainContent()}

        <Modal
          isOpen={modalState.type === "create" || modalState.type === "edit"}
          onClose={closeModal}
          title={
            modalState.type === "edit" ? "Editar Categoria" : "Nova Categoria"
          }
          description="Preencha as informações da categoria financeira"
          icon={
            <svg
              className="w-5 h-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z"
              />
            </svg>
          }
        >
          <CategoryForm
            onSubmit={handleSaveCategory}
            initialData={modalState.category ?? undefined}
            isLoading={isFormLoading}
          />
        </Modal>

        <Modal
          isOpen={modalState.type === "view"}
          onClose={closeModal}
          title="Detalhes da Categoria"
        >
          {modalState.category && (
            <div className="space-y-6">
              <div className="border-b border-gray-100 pb-4">
                <span className="text-xs font-semibold text-gray-400 uppercase tracking-wider">
                  Nome da Categoria
                </span>
                <p className="text-lg font-medium text-gray-900 mt-1">
                  {modalState.category.name}
                </p>
              </div>

              <div>
                <div className="flex items-center justify-between mb-3">
                  <span className="text-xs font-semibold text-gray-400 uppercase tracking-wider">
                    Subcategorias
                  </span>
                  <span className="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-gray-100 text-gray-700">
                    {modalState.category.subCategoryCount ?? 0}
                  </span>
                </div>

                {renderSubCategoriesContent()}
              </div>
            </div>
          )}
        </Modal>
      </div>
    </AppLayout>
  );
}
