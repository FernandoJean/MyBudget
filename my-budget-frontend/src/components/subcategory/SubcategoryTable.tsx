import { useEffect, useState, useMemo } from "react";
import {
  SubcategoryTableProps,
  Subcategory,
  SortBySubcategories,
  Column,
} from "../../types";
import { Pencil, Trash2 } from "lucide-react";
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
    await handleDeleteSubcategory(confirmId);
    setConfirmId(null);
    onReload();
  }

  const columns = useMemo<Column<Subcategory, SortBySubcategories>[]>(
    () => [
      {
        label: "Nome da Subcategoria",
        accessor: "name",
        sortable: true,
      },
      {
        label: "Categoria Pai",
        accessor: "categoryName",
        sortable: true,
        render: (row) => (
          <Badge variant="default">{row.categoryName ?? "Sem Categoria"}</Badge>
        ),
      },
      {
        label: "Ações",
        accessor: "id",
        render: (row) => (
          <div className="flex items-center gap-1">
            <button
              type="button"
              onClick={() => onEdit(row)}
              className="p-2 text-gray-400 hover:text-gray-600 hover:bg-gray-100 rounded-xl transition-all"
              title="Editar"
            >
              <Pencil size={18} />
            </button>
            <button
              type="button"
              onClick={() => setConfirmId(row.id)}
              className="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-xl transition-all"
              title="Excluir"
            >
              <Trash2 size={18} />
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
