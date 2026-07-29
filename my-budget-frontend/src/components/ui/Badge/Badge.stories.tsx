import type { Meta, StoryObj } from "@storybook/react-vite";
import { Badge } from "./Badge";

const meta: Meta<typeof Badge> = {
  title: "UI/Badge",
  component: Badge,
  tags: ["autodocs"],
  decorators: [
    (Story) => (
      <div className="flex items-center justify-center p-6 min-h-[200px]">
        <Story />
      </div>
    ),
  ],
  argTypes: {
    variant: {
      control: "select",
      options: ["default", "success", "danger", "warning"],
    },
  },
};

export default meta;
type Story = StoryObj<typeof Badge>;

export const Default: Story = {
  args: {
    variant: "default",
    children: "12 total",
  },
};

export const Success: Story = {
  args: {
    variant: "success",
    children: "Pago",
  },
};

export const Danger: Story = {
  args: {
    variant: "danger",
    children: "Atrasado",
  },
};

export const Warning: Story = {
  args: {
    variant: "warning",
    children: "Pendente",
  },
};
