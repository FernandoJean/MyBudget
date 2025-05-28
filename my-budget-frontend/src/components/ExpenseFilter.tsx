// ...seu import e props continuam iguais

import { FilterPeriodType, FilterPeriodTypeLabels } from "../enums";
import { ExpenseFilterProps } from "../types";

export function ExpenseFilter({
  periodType,
  onPeriodTypeChange,
  startDate,
  endDate,
  onStartDateChange,
  onEndDateChange,
}: Readonly<ExpenseFilterProps>) {
  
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
    <div className="max-w-md mx-auto p-4 border rounded-md shadow-sm bg-white">
      <label className="flex flex-col mb-4">
        <span className="mb-1 font-semibold text-gray-700">Período:</span>
        <select
          value={periodType}
          onChange={(e) =>
            onPeriodTypeChange(Number(e.target.value) as FilterPeriodType)
          }
          className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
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
        <div className="flex gap-4">
          <label className="flex flex-col flex-1">
            <span className="mb-1 font-semibold text-gray-700">
              Data Inicial:
            </span>
            <input
              type="date"
              value={startDate ?? ""}
              max={endDate ?? undefined}     
              onChange={(e) => handleStartDateChange(e.target.value)}
              className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            />
          </label>

          <label className="flex flex-col flex-1">
            <span className="mb-1 font-semibold text-gray-700">
              Data Final:
            </span>
            <input
              type="date"
              value={endDate ?? ""}
              min={startDate ?? undefined}     
              onChange={(e) => handleEndDateChange(e.target.value)}
              className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
            />
          </label>
        </div>
      )}
    </div>
  );
}
