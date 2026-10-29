import { useEffect, useState, useMemo } from "react";
import {
  SubcategoryTableProps,
  Subcategory,
  SortBySubcategories,
  Column,
} from "../../types";
import { Pencil, Trash2, Tag } from "lucide-react";
import { ConfirmModal, DataTable, Badge } from "..";
import toast from "react-hot-toast";
import { useDeleteSubcategory, useSortedSubcategories } from "../../hooks";

export function SubcategoryTable({
  subcategories,
  onEdit,
  onReload,
}: Readonly<SubcategoryTableProps>) {
  const {
    sortBySubcategories,
    sortDirection,
    handleSort,
    sortedSubcategories,
  } = useSortedSubcategories(subcategories);

  const {
    deleteSubcategory: handleDeleteSubcategory,
    isLoading: deleting,
    error,
  } = useDeleteSubcategory();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  useEffect(() => {
    if (error) toast.error(error);
  }, [error]);

  async function confirmDelete() {
    if (!confirmId) return;

    const success = await handleDeleteSubcategory(confirmId);

    if (success) {
      toast.success("Subcategoria excluída com sucesso!");
      onReload?.();
    }

    setConfirmId(null);
  }

  const columns = useMemo<
    (Column<Subcategory, SortBySubcategories> & { width?: string })[]
  >(
    () => [
      {
        label: "Nome da Subcategoria",
        accessor: "name",
        sortable: true,
        width: "50%",
        render: (row) => (
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-indigo-50 text-indigo-600 flex items-center justify-center shrink-0">
              <Tag size={16} />
            </div>
            <span className="font-semibold text-gray-900 text-sm truncate">
              {row.name}
            </span>
          </div>
        ),
      },
      {
        label: "Categoria Pai",
        accessor: "categoryName",
        sortable: true,
        width: "30%",
        render: (row) => (
          <Badge variant="default">{row.categoryName ?? "Sem Categoria"}</Badge>
        ),
      },
      {
        label: "Ações",
        accessor: "id",
        width: "20%",
        render: (row) => (
          <div className="flex items-center justify-center gap-1">
            <button
              type="button"
              onClick={() => onEdit(row)}
              className="p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
              title="Editar"
            >
              <Pencil size={17} />
            </button>
            <button
              type="button"
              onClick={() => setConfirmId(row.id)}
              className="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
              title="Excluir"
            >
              <Trash2 size={17} />
            </button>
          </div>
        ),
      },
    ],
    [onEdit],
  );

  return (
    <div className="space-y-6">
      <DataTable<Subcategory, SortBySubcategories>
        data={sortedSubcategories}
        columns={columns}
        sortBy={sortBySubcategories ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma subcategoria encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir subcategoria"
        message="Esta ação é irreversível. Tem certeza de que deseja excluir esta subcategoria?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Subcategoria"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={deleting}
      />
    </div>
  );
}