import { FilterPeriodType, FilterPeriodTypeLabels } from "../../../enums";
import { Select } from "../Select";
import { DatePicker } from "../DatePicker";

export interface PeriodFilterProps {
  periodType: FilterPeriodType;
  onPeriodTypeChange: (type: FilterPeriodType) => void;
  startDate?: string;
  endDate?: string;
  onStartDateChange: (date: string) => void;
  onEndDateChange: (date: string) => void;
}

export function PeriodFilter({
  periodType,
  onPeriodTypeChange,
  startDate,
  endDate,
  onStartDateChange,
  onEndDateChange,
}: Readonly<PeriodFilterProps>) {
  function handleStartDateChange(value: string) {
    if (endDate && value && value > endDate) {
      onEndDateChange(value);
    }
    onStartDateChange(value);
  }

  function handleEndDateChange(value: string) {
    if (startDate && value && value < startDate) {
      onStartDateChange(value);
    }
    onEndDateChange(value);
  }

  const periodOptions = Object.values(FilterPeriodType)
    .filter((v): v is FilterPeriodType => typeof v === "number")
    .map((type) => ({
      value: String(type),
      label: FilterPeriodTypeLabels[type],
    }));

  return (
    <div className="flex flex-wrap items-center gap-2.5">
      <div className="w-40">
        <Select
          compact
          aria-label="Período"
          value={String(periodType)}
          onValueChange={(value) =>
            onPeriodTypeChange(Number(value) as FilterPeriodType)
          }
          options={periodOptions}
        />
      </div>

      {/* Intervalo de Datas (Sempre que o tipo for Interval) */}
      {periodType === FilterPeriodType.Interval && (
        <div className="flex items-center gap-2">
          <div className="w-36">
            <DatePicker
              value={startDate}
              onChange={handleStartDateChange}
              placeholder="Data inicial"
              className="[&>div:first-child]:h-9 [&>div:first-child]:text-xs"
            />
          </div>

          <span className="text-xs text-gray-400">até</span>

          <div className="w-36">
            <DatePicker
              value={endDate}
              min={startDate}
              onChange={handleEndDateChange}
              placeholder="Data final"
              className="[&>div:first-child]:h-9 [&>div:first-child]:text-xs"
            />
          </div>
        </div>
      )}
    </div>
  );
}
