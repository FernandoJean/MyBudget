import type { Meta, StoryObj } from "@storybook/react-vite";
import { ContextualHelp } from "./ContextualHelp";

const meta: Meta<typeof ContextualHelp> = {
  title: "UI/ContextualHelp",
  component: ContextualHelp,
  tags: ["autodocs"],
  parameters: {
    layout: "centered",
  },
  argTypes: {
    description: {
      control: "text",
      description: "Texto explicativo exibido dentro do tooltip.",
    },
  },
};

export default meta;
type Story = StoryObj<typeof ContextualHelp>;

export const Default: Story = {
  args: {
    description: "Esta despesa é recorrente e vence todo dia 10.",
  },
};

export const LongText: Story = {
  args: {
    description:
      "Lançamento aprovado via integração bancária. O valor original sofreu reajuste devido à taxa de liquidação tardia.",
  },
};

export const InsideTableContext: Story = {
  render: (args) => (
    <div className="p-4 border border-gray-200 rounded-xl bg-white flex items-center justify-between gap-4 w-80">
      <div className="flex items-center gap-2">
        <span className="text-sm font-medium text-gray-800">
          Licença do Software
        </span>
        <ContextualHelp {...args} />
      </div>
      <span className="text-sm font-bold text-gray-900">R$ 150,00</span>
    </div>
  ),
  args: {
    description: "Cobrança mensal em Dólar convertida no fechamento da fatura.",
  },
};
