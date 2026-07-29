import type { Meta, StoryObj } from "@storybook/react-vite";
import toast from "react-hot-toast";
import { ToastProvider } from "./ToastProvider";
import { Button } from "../Button";

const ToastDemo = () => {
  return (
    <div className="p-8 bg-gray-50 min-h-[300px] flex items-center justify-center rounded-xl border border-gray-200 border-dashed">
      <ToastProvider />

      <div className="flex flex-col sm:flex-row gap-4">
        <Button
          variant="primary"
          onClick={() => toast.success("Despesa salva com sucesso!")}
        >
          Toast de Sucesso
        </Button>

        <Button
          variant="secondary"
          onClick={() => toast.error("Falha ao conectar com o servidor.")}
        >
          Toast de Erro
        </Button>

        <Button
          variant="secondary"
          onClick={() =>
            toast("Você tem faturas a vencer hoje.", { icon: "🔔" })
          }
        >
          Toast Customizado
        </Button>
      </div>
    </div>
  );
};

const meta: Meta<typeof ToastDemo> = {
  title: "UI/Toast",
  component: ToastDemo,
  parameters: {
    layout: "centered",
  },
};

export default meta;
type Story = StoryObj<typeof ToastDemo>;

export const Default: Story = {};
