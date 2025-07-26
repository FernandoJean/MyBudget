import { FilterPeriodType, FilterPeriodTypeLabels } from "../../enums";

interface PeriodFilterProps {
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
    if (endDate && value > endDate) {
      onEndDateChange(value);
    }
    onStartDateChange(value);
  }

  function handleEndDateChange(value: string) {
    if (startDate && value < startDate) {
      onStartDateChange(value);
    }
    onEndDateChange(value);
  }

  return (
    <div className="flex flex-wrap items-center gap-3">
      <label className="flex flex-col w-45">
        <span className="mb-1 font-semibold text-gray-700 text-sm">
          Período:
        </span>
        <select
          value={periodType}
          onChange={(e) =>
            onPeriodTypeChange(Number(e.target.value) as FilterPeriodType)
          }
          className="w-full rounded-md border border-gray-300 bg-white px-4 py-2 text-base shadow-sm focus:outline-none focus:ring-1 focus:ring-gray-300"
        >
          {Object.values(FilterPeriodType)
            .filter((v) => typeof v === "number")
            .map((type) => (
              <option key={type} value={type}>
                {FilterPeriodTypeLabels[type as FilterPeriodType]}
              </option>
            ))}
        </select>
      </label>

      {periodType === FilterPeriodType.Interval && (
        <div className="flex gap-3">
          <label className="flex flex-col w-40">
            <span className="mb-1 font-semibold text-gray-700 text-sm">
              Data Inicial:
            </span>
            <input
              type="date"
              value={startDate ?? ""}
              max={endDate ?? undefined}
              onChange={(e) => handleStartDateChange(e.target.value)}
              className="w-full rounded-md border border-gray-300 bg-white px-4 py-2 text-base shadow-sm focus:outline-none focus:ring-1 focus:ring-gray-300"
            />
          </label>

          <label className="flex flex-col w-40">
            <span className="mb-1 font-semibold text-gray-700 text-sm">
              Data Final:
            </span>
            <input
              type="date"
              value={endDate ?? ""}
              min={startDate ?? undefined}
              onChange={(e) => handleEndDateChange(e.target.value)}
              className="w-full rounded-md border border-gray-300 bg-white px-4 py-2 text-base shadow-sm focus:outline-none focus:ring-1 focus:ring-gray-300"
            />
          </label>
        </div>
      )}
    </div>
  );
}
