import type { Meta, StoryObj } from "@storybook/react-vite";
import { Textarea } from "./Textarea";

const meta: Meta<typeof Textarea> = {
  title: "UI/Textarea",
  component: Textarea,
  tags: ["autodocs"],
  decorators: [
    (Story) => (
      <div className="flex items-center justify-center p-6 min-h-[200px]">
        <div className="w-full max-w-sm">
          <Story />
        </div>
      </div>
    ),
  ],
};

export default meta;
type Story = StoryObj<typeof Textarea>;

export const Default: Story = {
  args: {
    label: "Observações",
    placeholder: "Digite aqui os detalhes adicionais...",
  },
};

export const WithError: Story = {
  args: {
    label: "Observações",
    error: "Este campo é obrigatório.",
    placeholder: "Algo deu errado...",
  },
};

export const Disabled: Story = {
  args: {
    label: "Observações",
    disabled: true,
    value: "Texto desabilitado",
  },
};
