import { useEffect, useState } from "react";
import { CategoryTableProps, Category, Column } from "../../types";
import { Pencil, Trash2 } from "lucide-react";
import { useDeleteCategory, useSortedCategories } from "../../hooks";
import toast from "react-hot-toast";
import { ConfirmModal, DataTable } from "..";

export function CategoryTable({
  categories,
  onEdit,
  onReload,
}: Readonly<CategoryTableProps>) {
  const { sortByCategories, sortDirection, handleSort, sortedCategories } =
    useSortedCategories(categories);

  const { handleDeleteCategory, error } = useDeleteCategory();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  function openDeleteModal(id: string) {
    setConfirmId(id);
  }

  function cancelDelete() {
    setConfirmId(null);
  }

  useEffect(() => {
    if (error) {
      toast.error(error);
    }
  }, [error]);

  async function confirmDelete() {
    if (!confirmId) return;

    await handleDeleteCategory(confirmId);
    setConfirmId(null);
    onReload?.();
  }

  const columns: Column<Category>[] = [
    { label: "Nome", accessor: "name", sortable: true },
    {
      label: "Ações",
      accessor: "actions",
      render: (row) => (
        <div className="flex gap-2">
          <button
            onClick={() => onEdit(row)}
            className="text-gray-400 hover:text-yellow-500"
          >
            <Pencil size={18} />
          </button>
          <button
            onClick={() => openDeleteModal(row.id)}
            className="text-gray-400 hover:text-red-500"
          >
            <Trash2 size={18} />
          </button>
        </div>
      ),
    },
  ];

  return (
    <>
      <DataTable<Category>
        data={sortedCategories}
        columns={columns}
        sortBy={sortByCategories ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma categoria encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Confirmar exclusão"
        message="Tem certeza que deseja excluir esta categoria? Esta ação não poderá ser desfeita."
        onConfirm={confirmDelete}
        onCancel={cancelDelete}
        confirmText="Excluir"
        cancelText="Cancelar"
      />
    </>
  );
}
