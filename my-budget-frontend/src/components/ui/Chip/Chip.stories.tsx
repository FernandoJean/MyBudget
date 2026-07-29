import type { Meta, StoryObj } from "@storybook/react-vite";
import { Chip } from "./Chip";

const meta: Meta<typeof Chip> = {
  title: "UI/Chip",
  component: Chip,
  tags: ["autodocs"],
  parameters: {
    layout: "centered",
  },
  argTypes: {
    label: { control: "text" },
    tooltip: { control: "text" },
    className: { control: "text" },
  },
};

export default meta;
type Story = StoryObj<typeof Chip>;

export const Default: Story = {
  args: {
    label: "25/04/2026",
    className: "bg-slate-100 text-slate-700",
  },
};

export const WithTooltip: Story = {
  args: {
    label: "25/04/2026",
    tooltip: "Vencimento em 4 dias",
    className: "bg-slate-100 text-slate-700",
  },
};

export const Overdue: Story = {
  args: {
    label: "10/04/2026",
    tooltip: "Vencido há 11 dias",
    className: "bg-rose-100 text-rose-800 font-semibold",
  },
};

export const DueToday: Story = {
  args: {
    label: "21/04/2026",
    tooltip: "Vence hoje!",
    className: "bg-amber-100 text-amber-800 font-semibold",
  },
};

export const Paid: Story = {
  args: {
    label: "Pago em 18/04/2026",
    tooltip: "Pagamento confirmado",
    className: "bg-emerald-100 text-emerald-800 font-semibold",
  },
};

export const StatusGallery: Story = {
  render: function Render() {
    return (
      <div className="flex flex-wrap items-center gap-3">
        <Chip
          label="10/04/2026"
          tooltip="Vencido"
          className="bg-rose-100 text-rose-800 font-semibold"
        />
        <Chip
          label="21/04/2026"
          tooltip="Vence hoje"
          className="bg-amber-100 text-amber-800 font-semibold"
        />
        <Chip
          label="28/04/2026"
          tooltip="A vencer"
          className="bg-slate-100 text-slate-700"
        />
        <Chip
          label="Pago"
          tooltip="Pagamento efetuado"
          className="bg-emerald-100 text-emerald-800 font-semibold"
        />
      </div>
    );
  },
};
