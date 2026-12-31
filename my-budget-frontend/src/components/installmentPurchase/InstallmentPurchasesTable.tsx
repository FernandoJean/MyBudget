import { useState } from "react";
import { Eye, Pencil, Trash2 } from "lucide-react";
import toast from "react-hot-toast";
import { PaymentMethod, PaymentMethodLabels } from "../../enums";
import { Column, InstallmentPurchase } from "../../types";
import { formatCurrency, formatDate } from "../../utils";
import { useDeleteInstallmentPurchase, useErrorToast } from "../../hooks";
import { ConfirmModal, DataTable } from "..";

interface InstallmentPurchasesTableProps {
  installmentPurchases: InstallmentPurchase[];
  onView: (item: InstallmentPurchase) => void;
  onEdit: (item: InstallmentPurchase) => void;
  onReload: () => void;
}

const actionClass =
  "p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg";

export function InstallmentPurchasesTable({
  installmentPurchases,
  onView,
  onEdit,
  onReload,
}: Readonly<InstallmentPurchasesTableProps>) {
  const [confirmId, setConfirmId] = useState<string | null>(null);
  const { deleteInstallmentPurchase, isLoading, error } =
    useDeleteInstallmentPurchase();

  useErrorToast(error);

  async function confirmDelete() {
    if (!confirmId) return;

    if (await deleteInstallmentPurchase(confirmId)) {
      toast.success("Parcelamento excluído com sucesso!");
      onReload();
    }

    setConfirmId(null);
  }

  const columns: Column<InstallmentPurchase, keyof InstallmentPurchase>[] = [
    { label: "Nome", accessor: "title" },
    {
      label: "Forma",
      accessor: "paymentMethod",
      render: (row) =>
        PaymentMethodLabels[PaymentMethod[row.paymentMethod]],
    },
    {
      label: "Parcela",
      accessor: "currentInstallment",
      render: (row) =>
        row.currentInstallment
          ? `${row.currentInstallment}/${row.installmentCount}`
          : "Quitado",
    },
    {
      label: "Valor",
      accessor: "installmentAmount",
      render: (row) => formatCurrency(row.installmentAmount),
    },
    {
      label: "Falta",
      accessor: "remainingAmount",
      render: (row) =>
        `${formatCurrency(row.remainingAmount)} (${row.remainingInstallments}x)`,
    },
    {
      label: "Próx. venc.",
      accessor: "nextDueDate",
      render: (row) => formatDate(row.nextDueDate) || "–",
    },
    {
      label: "Ações",
      accessor: "id",
      render: (row) => (
        <div className="flex justify-end gap-1">
          <button type="button" title="Detalhes" className={actionClass} onClick={() => onView(row)}>
            <Eye size={17} />
          </button>
          <button type="button" title="Editar" className={actionClass} onClick={() => onEdit(row)}>
            <Pencil size={17} />
          </button>
          <button type="button" title="Excluir" className={actionClass} onClick={() => setConfirmId(row.id)}>
            <Trash2 size={17} />
          </button>
        </div>
      ),
    },
  ];

  return (
    <>
      <DataTable<InstallmentPurchase, keyof InstallmentPurchase>
        data={installmentPurchases}
        columns={columns}
        emptyMessage="Nenhum parcelamento cadastrado."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir parcelamento"
        message="As prestações não pagas serão excluídas. As pagas continuam nas despesas. Deseja continuar?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={isLoading}
      />
    </>
  );
}