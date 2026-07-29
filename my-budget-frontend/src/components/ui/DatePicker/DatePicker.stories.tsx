import { Meta, StoryObj } from "@storybook/react-vite";
import { DatePicker } from "./DatePicker";

const meta: Meta<typeof DatePicker> = {
  title: "UI/DatePicker",
  component: DatePicker,
  parameters: {
    layout: "centered",
    backgrounds: {
      default: "light",
      values: [
        { name: "light", value: "#f8fafc" },
        { name: "white", value: "#ffffff" },
      ],
    },
  },
  tags: ["autodocs"],
  argTypes: {
    disabled: { control: "boolean" },
    error: { control: "boolean" },
  },
  decorators: [
    (Story) => (
      <div className="w-[300px]">
        <Story />
      </div>
    ),
  ],
};

export default meta;
type Story = StoryObj<typeof DatePicker>;

export const Default: Story = {
  args: {
    placeholder: "Selecione uma data",
  },
};

export const WithValue: Story = {
  args: {
    value: "2026-05-16",
  },
};

export const MinDate: Story = {
  args: {
    min: new Date().toISOString().split("T")[0],
  },
};

export const ErrorState: Story = {
  args: {
    error: true,
    value: "2026-02-30",
  },
};

export const Disabled: Story = {
  args: {
    disabled: true,
    value: "2026-05-16",
  },
};
