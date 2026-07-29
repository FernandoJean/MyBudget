import type { Meta, StoryObj } from "@storybook/react-vite";
import { fn } from "storybook/test";
import { useState } from "react";
import { Modal } from "./Modal";

const meta = {
  title: "UI/Modal",
  component: Modal,
  parameters: {
    layout: "centered",
  },
  tags: ["autodocs"],
  args: {
    isOpen: true,
    onClose: fn(),
    title: "Título do Modal",
    children: (
      <div className="space-y-3">
        <p className="text-gray-600">Este é o conteúdo dentro do modal.</p>
        <div className="p-4 bg-gray-50 rounded-lg border border-gray-100">
          Você pode colocar formulários, tabelas ou avisos aqui.
        </div>
      </div>
    ),
  },
} satisfies Meta<typeof Modal>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {};

function InteractiveModalWrapper(args: React.ComponentProps<typeof Modal>) {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <div className="p-8">
      <button
        type="button"
        onClick={() => setIsOpen(true)}
        className="bg-purple-600 text-white px-4 py-2 rounded-lg font-medium hover:bg-purple-700 transition-colors"
      >
        Abrir Modal
      </button>

      <Modal {...args} isOpen={isOpen} onClose={() => setIsOpen(false)} />
    </div>
  );
}

export const InteractiveDemo: Story = {
  render: (args) => <InteractiveModalWrapper {...args} />,
};
