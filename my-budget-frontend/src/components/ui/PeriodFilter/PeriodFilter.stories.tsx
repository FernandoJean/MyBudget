import type { Meta, StoryObj } from "@storybook/react-vite";
import { fn } from "storybook/test";
import { useState } from "react";
import { PeriodFilter } from "./PeriodFilter";
import { FilterPeriodType } from "../../../enums";

const meta = {
  title: "UI/PeriodFilter",
  component: PeriodFilter,
  parameters: {
    layout: "centered",
  },
  tags: ["autodocs"],
  args: {
    periodType: FilterPeriodType.Last30Days,
    onPeriodTypeChange: fn(),
    onStartDateChange: fn(),
    onEndDateChange: fn(),
  },
} satisfies Meta<typeof PeriodFilter>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {};

export const WithInterval: Story = {
  args: {
    periodType: FilterPeriodType.Interval,
    startDate: "2026-07-01",
    endDate: "2026-07-28",
  },
};

function InteractivePeriodFilterWrapper(
  args: React.ComponentProps<typeof PeriodFilter>,
) {
  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    args.periodType ?? FilterPeriodType.Last30Days,
  );
  const [startDate, setStartDate] = useState<string | undefined>("2026-07-01");
  const [endDate, setEndDate] = useState<string | undefined>("2026-07-28");

  return (
    <div className="p-4 bg-gray-50 rounded-xl border border-gray-200">
      <PeriodFilter
        {...args}
        periodType={periodType}
        onPeriodTypeChange={(type) => {
          setPeriodType(type);
          args.onPeriodTypeChange(type);
        }}
        startDate={startDate}
        onStartDateChange={(date) => {
          setStartDate(date);
          args.onStartDateChange(date);
        }}
        endDate={endDate}
        onEndDateChange={(date) => {
          setEndDate(date);
          args.onEndDateChange(date);
        }}
      />
    </div>
  );
}

export const InteractiveDemo: Story = {
  render: (args) => <InteractivePeriodFilterWrapper {...args} />,
};
