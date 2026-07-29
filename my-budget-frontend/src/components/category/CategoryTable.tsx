import { useEffect, useState, useMemo } from "react";
import { CategoryTableProps, Category, Column } from "../../types";
import { Eye, Pencil, Trash2 } from "lucide-react";
import { useDeleteCategory, useSortedCategories } from "../../hooks";
import toast from "react-hot-toast";
import { ConfirmModal, DataTable, Badge } from "..";

export function CategoryTable({
  categories,
  onEdit,
  onReload,
  onView,
}: Readonly<CategoryTableProps>) {
  const { sortByCategories, sortDirection, handleSort, sortedCategories } =
    useSortedCategories(categories);

  const { handleDeleteCategory, loading, error } = useDeleteCategory();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  useEffect(() => {
    if (error) toast.error(error);
  }, [error]);

  async function confirmDelete() {
    if (!confirmId) return;
    await handleDeleteCategory(confirmId);
    setConfirmId(null);
    onReload();
  }

  const columns = useMemo<Column<Category>[]>(
    () => [
      {
        label: "Nome da Categoria",
        accessor: "name",
        sortable: true,
      },
      {
        label: "Subcategorias",
        accessor: "subCategoryCount",
        sortable: true,
        render: (row) => (
          <Badge variant={row.subCategoryCount > 0 ? "default" : "warning"}>
            {row.subCategoryCount ?? 0} total
          </Badge>
        ),
      },
      {
        label: "Ações",
        accessor: "id",
        render: (row) => (
          <div className="flex items-center gap-1">
            <button
              onClick={() => onView(row)}
              className="p-2 text-gray-400 hover:text-gray-600 hover:bg-gray-100 rounded-xl transition-all"
              title="Visualizar"
            >
              <Eye size={18} />
            </button>
            <button
              onClick={() => onEdit(row)}
              className="p-2 text-gray-400 hover:text-gray-600 hover:bg-gray-100 rounded-xl transition-all"
              title="Editar"
            >
              <Pencil size={18} />
            </button>
            <button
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
    [onEdit, onView],
  );

  return (
    <div className="space-y-6">
      <DataTable<Category>
        data={sortedCategories}
        columns={columns}
        sortBy={sortByCategories}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma categoria encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir categoria"
        message="Esta ação é irreversível. Todas as subcategorias associadas também podem ser afetadas. Tem certeza?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Categoria"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={loading}
      />
    </div>
  );
}
