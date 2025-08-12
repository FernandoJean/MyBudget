import { useEffect, useState } from "react";
import { CategoryTableProps, SortByCategories } from "../../types";
import { Pencil, Trash2 } from "lucide-react";
import { ConfirmModal } from "../ui/ConfirmModal";
import { useDeleteCategory, useSortedCategories } from "../../hooks";
import toast from "react-hot-toast";

export function CategoryTable({
  categories,
  onEdit,
  onReload,
}: Readonly<CategoryTableProps>) {
  const { sortByCategories, sortDirection, handleSort, sortedCategories } =
    useSortedCategories(categories);
  const { handleDeleteCategory, loading: deleting, error } = useDeleteCategory();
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

  function renderSortIcon(column: SortByCategories) {
    const isActive = sortByCategories === column;

    return (
      <span className="flex flex-col text-xs leading-none">
        <span
          className={
            isActive && sortDirection === "asc" ? "text-white" : "text-gray-400"
          }
        >
          ▲
        </span>
        <span
          className={
            isActive && sortDirection === "desc"
              ? "text-white"
              : "text-gray-400"
          }
        >
          ▼
        </span>
      </span>
    );
  }

  if (categories.length === 0) {
    return (
      <p className="text-gray-500 italic">Nenhuma categoria encontrada.</p>
    );
  }

  return (
    <>
      <table className="min-w-full border-collapse border border-gray-300">
        <thead className="bg-gray-800">
          <tr>
            {[
              { label: "Nome", column: "name" },
              { label: "Ações", column: "actions" },
            ].map(({ label, column }) => (
              <th
                key={column}
                className="border border-gray-300 px-4 py-2 text-left text-white cursor-pointer select-none"
                onClick={() =>
                  column !== "actions" && handleSort(column as SortByCategories)
                }
              >
                <div className="flex justify-between items-center">
                  <span>{label}</span>
                  {column !== "actions" &&
                    renderSortIcon(column as SortByCategories)}
                </div>
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {sortedCategories.map(({ id, name }) => (
            <tr key={id} className="hover:bg-gray-100 group">
              <td className="border border-gray-300 px-4 py-2">{name}</td>
              <td className="border border-gray-300 px-4 py-2">
                <div className="flex gap-2">
                  <button
                    onClick={() => onEdit({ id, name })}
                    className="text-gray-400 hover:text-yellow-500 transition-colors"
                    title="Editar"
                  >
                    <Pencil size={18} />
                  </button>
                  <button
                    onClick={() => openDeleteModal(id)}
                    disabled={deleting}
                    className="text-gray-400 hover:text-red-500 transition-colors"
                    title="Excluir"
                  >
                    <Trash2 size={18} />
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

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
