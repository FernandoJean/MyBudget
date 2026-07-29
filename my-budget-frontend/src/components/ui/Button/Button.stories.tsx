import type { Meta, StoryObj } from "@storybook/react-vite";
import { Button } from "./Button";

const meta: Meta<typeof Button> = {
  title: "UI/Button",
  component: Button,
  tags: ["autodocs"],
  argTypes: {
    variant: {
      control: "select",
      options: ["primary", "secondary", "danger"],
    },
  },
};

export default meta;
type Story = StoryObj<typeof Button>;

export const Primary: Story = {
  args: {
    children: "Confirmar",
    variant: "primary",
  },
};

export const Danger: Story = {
  args: {
    children: "Excluir",
    variant: "danger",
  },
};

export const Disabled: Story = {
  args: {
    children: "Salvar",
    variant: "primary",
    disabled: true,
  },
};

export const FullWidth: Story = {
  args: {
    children: "Login",
    variant: "primary",
    className: "w-full",
  },
};

export const Loading: Story = {
  args: {
    children: "Enviando...",
    variant: "primary",
    isLoading: true,
  },
};
