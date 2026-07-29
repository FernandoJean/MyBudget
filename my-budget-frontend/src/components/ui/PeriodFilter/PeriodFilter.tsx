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
    <div className="flex flex-wrap items-end gap-3">
      <div className="w-48">
        <Select
          label="Período"
          value={String(periodType)}
          onValueChange={(value) =>
            onPeriodTypeChange(Number(value) as FilterPeriodType)
          }
          options={periodOptions}
        />
      </div>

      {/* Intervalo de Datas (Sempre que o tipo for Interval) */}
      {periodType === FilterPeriodType.Interval && (
        <div className="flex gap-3 items-end">
          <div className="flex flex-col gap-1.5 w-40">
            <span className="text-xs font-bold text-gray-500 uppercase ml-1">
              Data Inicial
            </span>
            <DatePicker
              value={startDate}
              onChange={handleStartDateChange}
              placeholder="Selecione"
            />
          </div>

          <div className="flex flex-col gap-1.5 w-40">
            <span className="text-xs font-bold text-gray-500 uppercase ml-1">
              Data Final
            </span>
            <DatePicker
              value={endDate}
              min={startDate}
              onChange={handleEndDateChange}
              placeholder="Selecione"
            />
          </div>
        </div>
      )}
    </div>
  );
}
