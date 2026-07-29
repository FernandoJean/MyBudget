import type { Meta, StoryObj } from "@storybook/react-vite";
import { FormField } from "./FormField";
import { Input } from "../Input";
import { Textarea } from "../Textarea";

const meta = {
  title: "UI/FormField",
  component: FormField,
  parameters: {
    layout: "centered",
  },
  tags: ["autodocs"],
  args: {
    label: "Nome do Campo",
    id: "field-demo",
    children: null,
  },
} satisfies Meta<typeof FormField>;

export default meta;
type Story = StoryObj<typeof meta>;

export const WithInput: Story = {
  args: {
    children: <Input id="field-demo" placeholder="Digite um valor..." />,
  },
  render: (args) => (
    <div className="w-80">
      <FormField {...args} />
    </div>
  ),
};

export const WithTextarea: Story = {
  args: {
    label: "Observações",
    id: "textarea-demo",
    children: (
      <Textarea id="textarea-demo" placeholder="Detalhes adicionais..." />
    ),
  },
  render: (args) => (
    <div className="w-80">
      <FormField {...args} />
    </div>
  ),
};
