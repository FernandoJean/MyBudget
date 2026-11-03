import { useState, useCallback } from "react";
import { Plus, CreditCard } from "lucide-react";
import toast from "react-hot-toast";
import {
  Button,
  PaymentCardForm,
  PaymentCardsTable,
  Modal,
} from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { PaymentCard, PaymentCardInput } from "../types";
import {
  useCreatePaymentCard,
  useUpdatePaymentCard,
  usePaymentCards,
  useErrorToast,
  useEscKey,
} from "../hooks";

export function PaymentCardsPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<PaymentCard | null>(null);

  const {
    createPaymentCard,
    isLoading: isCreating,
    error: createError,
  } = useCreatePaymentCard();

  const {
    updatePaymentCard,
    isLoading: isUpdating,
    error: updateError,
  } = useUpdatePaymentCard();

  const {
    paymentCards,
    isLoading: loadingCards,
    error: errorCards,
  } = usePaymentCards({ reloadTrigger });

  const reloadCards = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  const closeModal = useCallback(() => {
    setIsModalOpen(false);
    setEditingItem(null);
  }, []);

  const openCreateModal = useCallback(() => {
    setEditingItem(null);
    setIsModalOpen(true);
  }, []);

  const openEditModal = useCallback((card: PaymentCard) => {
    setEditingItem(card);
    setIsModalOpen(true);
  }, []);

  async function handleSaveCard(cardData: PaymentCardInput) {
    if (editingItem) {
      const success = await updatePaymentCard(editingItem.id, cardData);
      if (success) {
        toast.success("Cartão atualizado com sucesso!");
        closeModal();
        reloadCards();
      }
    } else {
      const result = await createPaymentCard(cardData);
      if (result) {
        toast.success("Cartão cadastrado com sucesso!");
        closeModal();
        reloadCards();
      }
    }
  }

  useEscKey(closeModal, isModalOpen);
  useErrorToast(createError);
  useErrorToast(updateError);
  useErrorToast(errorCards);

  const isFormLoading = isCreating || isUpdating;

  const renderMainContent = () => {
    if (loadingCards) {
      return (
        <div className="flex flex-col items-center justify-center py-16 bg-white rounded-xl border border-gray-200/80 shadow-sm">
          <div className="w-8 h-8 border-3 border-amber-600 border-t-transparent rounded-full animate-spin" />
          <p className="text-sm font-medium text-gray-500 mt-3">
            Carregando cartões...
          </p>
        </div>
      );
    }

    if (errorCards) {
      return (
        <div className="p-4 rounded-xl bg-red-50 border border-red-200 text-red-700 text-sm font-medium">
          {errorCards}
        </div>
      );
    }

    return (
      <PaymentCardsTable
        paymentCards={paymentCards}
        onReload={reloadCards}
        onEdit={openEditModal}
      />
    );
  };

  return (
    <AppLayout>
      <div className="max-w-6xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-2xl font-bold text-gray-900 tracking-tight sm:text-3xl">
              Cartões de Pagamento
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Gerencie seus cartões e instituições financeiras vinculadas.
            </p>
          </div>

          <Button
            type="button"
            variant="primary"
            onClick={openCreateModal}
            className="flex items-center justify-center gap-2 font-medium"
          >
            <Plus size={18} />
            <span>Novo Cartão</span>
          </Button>
        </div>

        {renderMainContent()}

        <Modal
          isOpen={isModalOpen}
          onClose={closeModal}
          title={editingItem ? "Editar Cartão" : "Novo Cartão"}
          description="Preencha as informações do cartão de pagamento"
          icon={<CreditCard className="w-5 h-5 text-amber-600" />}
        >
          <PaymentCardForm
            initialData={editingItem ?? undefined}
            onSubmit={handleSaveCard}
            isLoading={isFormLoading}
          />
        </Modal>
      </div>
    </AppLayout>
  );
}
