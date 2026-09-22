import { useEffect, useState, useMemo } from "react";
import { CategoryTableProps, Category, Column } from "../../types";
import { Eye, Pencil, Trash2, Folder } from "lucide-react";
import { useDeleteCategory, useSortedCategories } from "../../hooks";
import toast from "react-hot-toast";
import { ConfirmModal, DataTable } from "..";

export function CategoryTable({
  categories,
  onEdit,
  onReload,
  onView,
}: Readonly<CategoryTableProps>) {
  const { sortBy, sortDirection, toggleSort, sortedCategories } =
    useSortedCategories(categories);

  const { deleteCategory, isLoading, error } = useDeleteCategory();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  useEffect(() => {
    if (error) toast.error(error);
  }, [error]);

  async function confirmDelete() {
    if (!confirmId) return;

    const success = await deleteCategory(confirmId);

    if (success) {
      toast.success("Categoria excluída com sucesso!");
    }

    setConfirmId(null);
    onReload();
  }

  const columns = useMemo<(Column<Category> & { width?: string })[]>(
    () => [
      {
        label: "Nome da Categoria",
        accessor: "name",
        sortable: true,
        width: "45%",
        render: (row) => (
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-indigo-50 text-indigo-600 flex items-center justify-center shrink-0">
              <Folder size={16} />
            </div>
            <span className="font-semibold text-gray-900 text-sm truncate">
              {row.name}
            </span>
          </div>
        ),
      },
      {
        label: "Subcategorias",
        accessor: "subCategoryCount",
        sortable: true,
        width: "35%",
        render: (row) => {
          const count = row.subCategoryCount ?? 0;
          const hasSub = count > 0;
          return (
            <span
              className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium border ${
                hasSub
                  ? "bg-slate-50 text-slate-700 border-slate-200"
                  : "bg-amber-50 text-amber-700 border-amber-200/60"
              }`}
            >
              <span
                className={`w-1.5 h-1.5 rounded-full ${
                  hasSub ? "bg-slate-400" : "bg-amber-400"
                }`}
              />
              {count} {count === 1 ? "subcategoria" : "subcategorias"}
            </span>
          );
        },
      },
      {
        label: "Ações",
        accessor: "id",
        width: "20%",
        render: (row) => (
          <div className="flex items-center justify-end gap-1">
            <button
              type="button"
              onClick={() => onView(row)}
              className="p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
              title="Visualizar"
            >
              <Eye size={17} />
            </button>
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
    [onEdit, onView],
  );

  return (
    <div className="space-y-6">
      <DataTable<Category>
        data={sortedCategories}
        columns={columns}
        sortBy={sortBy}
        sortDirection={sortDirection}
        onSort={toggleSort}
        emptyMessage="Nenhuma categoria encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir categoria"
        message="Esta ação é irreversível. Todas as subcategorias associadas também serão afetadas."
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Categoria"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={isLoading}
      />
    </div>
  );
}
