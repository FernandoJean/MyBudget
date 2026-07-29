import type { Meta, StoryObj } from "@storybook/react-vite";
import { Input } from "./Input";

const meta: Meta<typeof Input> = {
  title: "UI/Input",
  component: Input,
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
    type: {
      control: "select",
      options: ["text", "password", "email", "date", "number"],
    },
  },
};

export default meta;
type Story = StoryObj<typeof Input>;

export const Default: Story = {
  args: {
    label: "E-mail",
    placeholder: "exemplo@email.com",
  },
};

export const PasswordToggle: Story = {
  args: {
    label: "Senha de Acesso",
    type: "password",
    placeholder: "Digite sua senha",
  },
};

export const DateInput: Story = {
  args: {
    label: "Data de Vencimento",
    type: "date",
  },
};

export const WithError: Story = {
  args: {
    label: "E-mail",
    defaultValue: "email-invalido",
    error: "Por favor, insira um e-mail válido.",
  },
};

export const Disabled: Story = {
  args: {
    label: "Usuário",
    disabled: true,
    value: "joao.silva",
  },
};
