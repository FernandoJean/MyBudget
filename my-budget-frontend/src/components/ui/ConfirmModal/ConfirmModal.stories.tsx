import type { Meta, StoryObj } from "@storybook/react-vite";
import { ConfirmModal } from "./ConfirmModal";

const meta: Meta<typeof ConfirmModal> = {
  title: "UI/ConfirmModal",
  component: ConfirmModal,
  tags: ["autodocs"],
  args: {
    isOpen: true,
    onConfirm: () => console.log("Ação confirmada! Executando mutação..."),
    onCancel: () => console.log("Ação cancelada! Fechando janela..."),
  },
};

export default meta;
type Story = StoryObj<typeof ConfirmModal>;

export const DeleteItemMode: Story = {
  args: {
    title: "Confirmar exclusão",
    message:
      "Tem certeza que deseja excluir esta categoria? Esta ação é definitiva e removerá os vínculos associados.",
    confirmText: "Excluir",
    cancelText: "Cancelar",
    confirmVariant: "danger",
  },
};

export const UnsavedChangesMode: Story = {
  args: {
    title: "Descartar alterações?",
    message:
      "Você modificou dados deste formulário. Se fechar agora, todos os dados preenchidos serão perdidos.",
    confirmText: "Descartar",
    cancelText: "Continuar editando",
    confirmVariant: "primary",
  },
};
