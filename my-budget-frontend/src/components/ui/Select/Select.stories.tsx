import type { Meta, StoryObj } from "@storybook/react-vite";
import { Select } from "./Select";

const meta: Meta<typeof Select> = {
  title: "UI/Select",
  component: Select,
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
  argTypes: {
    disabled: { control: "boolean" },
    error: { control: "text" },
  },
};

export default meta;
type Story = StoryObj<typeof Select>;

export const Default: Story = {
  args: {
    label: "Categoria",
    options: [
      { value: "", label: "Selecione uma opção" },
      { value: "1", label: "Alimentação" },
      { value: "2", label: "Transporte" },
    ],
  },
};

export const WithError: Story = {
  args: {
    label: "Categoria",
    error: "Este campo é obrigatório",
    options: [{ value: "", label: "Selecione..." }],
  },
};

export const Disabled: Story = {
  args: {
    label: "Status",
    disabled: true,
    options: [{ value: "1", label: "Bloqueado para edição" }],
  },
};
