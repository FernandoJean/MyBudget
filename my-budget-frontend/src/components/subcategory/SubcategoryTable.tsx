import { useState, useEffect } from "react";
import {
  SubcategoryTableProps,
  Subcategory,
  SortBySubcategories,
  Column,
} from "../../types";
import { Pencil, Trash2 } from "lucide-react";
import { ConfirmModal, DataTable } from "..";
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
    handleDeleteSubcategory,
    loading: deleting,
    error,
  } = useDeleteSubcategory();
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
    await handleDeleteSubcategory(confirmId);
    setConfirmId(null);
    onReload?.();
  }

  const columns: Column<Subcategory, SortBySubcategories>[] = [
    { label: "Nome", accessor: "name", sortable: true },
    { label: "Categoria", accessor: "categoryName", sortable: true },
    {
      label: "Ações",
      accessor: "actions",
      render: (row) => (
        <div className="flex gap-2">
          <button
            onClick={() => onEdit(row)}
            className="text-gray-400 hover:text-yellow-500"
            title="Editar"
          >
            <Pencil size={18} />
          </button>
          <button
            onClick={() => openDeleteModal(row.id)}
            disabled={deleting}
            className="text-gray-400 hover:text-red-500"
            title="Excluir"
          >
            <Trash2 size={18} />
          </button>
        </div>
      ),
    },
  ];

  return (
    <>
      <DataTable
        data={sortedSubcategories}
        columns={columns}
        sortBy={sortBySubcategories ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma subcategoria encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Confirmar exclusão"
        message="Tem certeza que deseja excluir esta subcategoria? Esta ação não poderá ser desfeita."
        onConfirm={confirmDelete}
        onCancel={cancelDelete}
        confirmText="Excluir"
        cancelText="Cancelar"
        loading={deleting}
      />
    </>
  );
}
