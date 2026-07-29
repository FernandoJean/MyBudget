import type { Meta, StoryObj } from "@storybook/react-vite";
import { useState } from "react";
import { DropdownSelect } from "./DropdownSelect";
import { PaymentStatus } from "../../../enums";
import { DropdownOption, DropdownSelectProps } from "../../../types";

const meta: Meta<DropdownSelectProps<PaymentStatus>> = {
  title: "UI/DropdownSelect",
  component: DropdownSelect,
  tags: ["autodocs"],
  parameters: {
    layout: "centered",
  },
  argTypes: {
    disabled: { control: "boolean" },
    fullWidth: { control: "boolean" },
  },
};

export default meta;

type Story = StoryObj<DropdownSelectProps<PaymentStatus>>;

const paymentOptions: DropdownOption<PaymentStatus>[] = [
  { value: PaymentStatus.Unpaid, label: "Não pago" },
  { value: PaymentStatus.Paid, label: "Pago" },
];

export const Default: Story = {
  render: function Render(args) {
    const [status, setStatus] = useState<PaymentStatus>(PaymentStatus.Unpaid);
    return (
      <div className="w-48">
        <DropdownSelect<PaymentStatus>
          {...args}
          value={status}
          onChange={(newVal) => setStatus(newVal)}
        />
      </div>
    );
  },
  args: {
    options: paymentOptions,
    buttonClassName: "bg-gray-100 hover:bg-gray-200 text-gray-800",
    disabled: false,
  },
};

export const UnpaidStatus: Story = {
  render: function Render() {
    const [status, setStatus] = useState<PaymentStatus>(PaymentStatus.Unpaid);
    return (
      <div className="w-36">
        <DropdownSelect<PaymentStatus>
          value={status}
          onChange={(newVal) => setStatus(newVal)}
          options={paymentOptions}
          buttonClassName="bg-rose-100 text-rose-800 font-semibold hover:bg-rose-200"
        />
      </div>
    );
  },
};

export const PaidStatus: Story = {
  render: function Render() {
    const [status, setStatus] = useState<PaymentStatus>(PaymentStatus.Paid);
    return (
      <div className="w-36">
        <DropdownSelect<PaymentStatus>
          value={status}
          onChange={(newVal) => setStatus(newVal)}
          options={paymentOptions}
          buttonClassName="bg-emerald-100 text-emerald-800 font-semibold hover:bg-emerald-200"
        />
      </div>
    );
  },
};

export const InteractiveStatusBadge: Story = {
  render: function Render() {
    const [status, setStatus] = useState<PaymentStatus>(PaymentStatus.Unpaid);
    const isPaid = status === PaymentStatus.Paid;

    return (
      <div className="w-36">
        <DropdownSelect<PaymentStatus>
          value={status}
          onChange={(newVal) => setStatus(newVal)}
          options={paymentOptions}
          buttonClassName={`font-semibold transition-colors ${
            isPaid
              ? "bg-emerald-100 text-emerald-800 hover:bg-emerald-200"
              : "bg-rose-100 text-rose-800 hover:bg-rose-200"
          }`}
        />
      </div>
    );
  },
};

export const Disabled: Story = {
  render: () => (
    <div className="w-48">
      <DropdownSelect<PaymentStatus>
        value={PaymentStatus.Unpaid}
        onChange={() => {}}
        options={paymentOptions}
        disabled={true}
        buttonClassName="bg-gray-100 text-gray-500"
      />
    </div>
  ),
};
