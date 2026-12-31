import { PaymentStatusLabels, PaymentStatus } from "../../enums";
import { formatCurrency, formatDate } from "../../utils";
import { useErrorToast, useGetInstallmentPurchaseById } from "../../hooks";
import { Modal } from "..";

interface InstallmentDetailsModalProps {
  purchaseId: string | null;
  onClose: () => void;
}

export function InstallmentDetailsModal({
  purchaseId,
  onClose,
}: Readonly<InstallmentDetailsModalProps>) {
  const { detail, isLoading, error } =
    useGetInstallmentPurchaseById(purchaseId);

  useErrorToast(error);

  const purchase = detail?.purchase;
  // Inclui as que já estavam quitadas antes do cadastro
  const paid = purchase
    ? purchase.installmentCount - purchase.remainingInstallments
    : 0;

  return (
    <Modal
      isOpen={!!purchaseId}
      onClose={onClose}
      title={purchase?.title ?? "Detalhes"}
      description={
        purchase
          ? `${paid} de ${purchase.installmentCount} quitadas · falta ${formatCurrency(purchase.remainingAmount)}`
          : undefined
      }
    >
      {isLoading && <p className="text-sm text-gray-500">Carregando...</p>}

      {purchase && (
        <div className="space-y-4">
          <div className="h-2 rounded-full bg-gray-100">
            <div
              className="h-2 rounded-full bg-emerald-500"
              style={{ width: `${(paid / purchase.installmentCount) * 100}%` }}
            />
          </div>

          <ul className="max-h-80 overflow-y-auto divide-y divide-gray-100 text-sm tabular-nums pr-3">
            {detail.installments.map((item) => (
              <li
                key={item.expenseId}
                className="grid grid-cols-[3.5rem_1fr_1fr_5rem] items-center gap-3 py-2"
              >
                <span>
                  {item.number}/{purchase.installmentCount}
                </span>
                <span className="text-center">{formatDate(item.dueDate)}</span>
                <span className="text-right">
                  {formatCurrency(item.amount)}
                </span>
                <span
                  className={`text-right ${
                    item.paymentStatus === PaymentStatus.Paid
                      ? "text-emerald-600"
                      : "text-amber-600"
                  }`}
                >
                  {PaymentStatusLabels[item.paymentStatus]}
                </span>
              </li>
            ))}
          </ul>
        </div>
      )}
    </Modal>
  );
}
