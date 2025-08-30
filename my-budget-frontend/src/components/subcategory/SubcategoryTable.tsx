import { useEffect, useState } from "react";
import { SortBySubcategories, SubcategoryTableProps } from "../../types";
import { ConfirmModal } from "..";
import { useSortedSubcategories } from "../../hooks/subcategory/useSortedSubcategories";
import { Pencil, Trash2 } from "lucide-react";
import { useDeleteSubcategory } from "../../hooks";
import toast from "react-hot-toast";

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
  const { handleDeleteSubcategory, loading: deleting, error } = useDeleteSubcategory();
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

  function renderSortIcon(column: SortBySubcategories) {
    const isActive = sortBySubcategories === column;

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

  if (subcategories.length === 0) {
    return (
      <p className="text-gray-500 italic">Nenhuma subcategoria encontrada.</p>
    );
  }

  return (
    <>
      <table className="min-w-full border-collapse border border-gray-300">
        <thead className="bg-gray-800">
          <tr>
            {[
              { label: "Nome", column: "name" },
              { label: "Categoria", column: "categoryName" },
              { label: "Ações", column: "actions" },
            ].map(({ label, column }) => (
              <th
                key={column}
                className="border border-gray-300 px-4 py-2 text-left text-white cursor-pointer select-none"
                onClick={() =>
                  column !== "actions" &&
                  handleSort(column as SortBySubcategories)
                }
              >
                <div className="flex justify-between items-center">
                  <span>{label}</span>
                  {column !== "actions" &&
                    renderSortIcon(column as SortBySubcategories)}
                </div>
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {sortedSubcategories.map(({ id, name, categoryId, categoryName }) => (
            <tr key={id} className="hover:bg-gray-100 group">
              <td className="border border-gray-300 px-4 py-2">{name}</td>
              <td className="border border-gray-300 px-4 py-2">{categoryName}</td>
              <td className="border border-gray-300 px-4 py-2">
                <div className="flex gap-2">
                  <button
                    onClick={() => onEdit({ id, name, categoryId, categoryName })}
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
        message="Tem certeza que deseja excluir esta subcategoria? Esta ação não poderá ser desfeita."
        onConfirm={confirmDelete}
        onCancel={cancelDelete}
        confirmText="Excluir"
        cancelText="Cancelar"
      />
    </>
  );
}
