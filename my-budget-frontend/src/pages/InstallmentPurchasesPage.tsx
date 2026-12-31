import { useState } from "react";
import toast from "react-hot-toast";
import { Plus } from "lucide-react";

import { AppLayout } from "../components/layout/AppLayout";
import {
  Button,
  InstallmentDetailsModal,
  InstallmentPurchaseForm,
  InstallmentPurchasesTable,
  Modal,
} from "../components";
import {
  useCreateInstallmentPurchase,
  useErrorToast,
  useGetInstallmentPurchases,
  usePaymentCards,
  useSubcategories,
  useUpdateInstallmentPurchase,
} from "../hooks";
import {
  CreateInstallmentPurchaseDto,
  InstallmentPurchase,
  UpdateInstallmentPurchaseDto,
} from "../types";

export function InstallmentPurchasesPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<InstallmentPurchase | null>(
    null,
  );
  const [viewingId, setViewingId] = useState<string | null>(null);

  const { subcategories } = useSubcategories({});
  const { paymentCards } = usePaymentCards();
  const { installmentPurchases, error, refetch } = useGetInstallmentPurchases();
  const {
    createInstallmentPurchase,
    isLoading: isCreating,
    error: createError,
  } = useCreateInstallmentPurchase();
  const {
    updateInstallmentPurchase,
    isLoading: isUpdating,
    error: updateError,
  } = useUpdateInstallmentPurchase();

  useErrorToast(error);
  useErrorToast(createError);
  useErrorToast(updateError);

  function openModal(item: InstallmentPurchase | null) {
    setEditingItem(item);
    setIsModalOpen(true);
  }

  function closeModal() {
    setIsModalOpen(false);
    setEditingItem(null);
  }

  function finish(message: string) {
    toast.success(message);
    closeModal();
    refetch();
  }

  async function handleCreate(data: CreateInstallmentPurchaseDto) {
    if (await createInstallmentPurchase(data)) {
      finish("Parcelamento cadastrado com sucesso!");
    }
  }

  async function handleUpdate(data: UpdateInstallmentPurchaseDto) {
    if (!editingItem) return;

    if (await updateInstallmentPurchase(editingItem.id, data)) {
      finish("Parcelamento atualizado com sucesso!");
    }
  }

  return (
    <AppLayout>
      <div className="max-w-6xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-2xl font-bold text-gray-900 tracking-tight sm:text-3xl">
              Parcelamentos
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Acompanhe compras parceladas, carnês e financiamentos.
            </p>
          </div>

          <Button
            type="button"
            variant="primary"
            onClick={() => openModal(null)}
            className="flex items-center justify-center gap-2 font-medium"
          >
            <Plus size={18} />
            <span>Novo parcelamento</span>
          </Button>
        </div>

        <InstallmentPurchasesTable
          installmentPurchases={installmentPurchases}
          onView={(item) => setViewingId(item.id)}
          onEdit={openModal}
          onReload={refetch}
        />

        <Modal
          isOpen={isModalOpen}
          onClose={closeModal}
          title={editingItem ? "Editar parcelamento" : "Novo parcelamento"}
        >
          <InstallmentPurchaseForm
            key={editingItem?.id ?? "new"}
            initialData={editingItem}
            subcategories={subcategories}
            paymentCards={paymentCards}
            onCreate={handleCreate}
            onUpdate={handleUpdate}
            isLoading={isCreating || isUpdating}
          />
        </Modal>

        <InstallmentDetailsModal
          purchaseId={viewingId}
          onClose={() => setViewingId(null)}
        />
      </div>
    </AppLayout>
  );
}