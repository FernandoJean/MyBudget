import { useState } from "react";
import dayjs from "dayjs";
import { DateFilterProps } from "../../../types";
import { Select } from "../Select";
import { DatePicker } from "../DatePicker";

type FilterMode = "month" | "year" | "custom";

const FILTER_OPTIONS = [
  { value: "month", label: "Mês atual" },
  { value: "year", label: "Ano atual" },
  { value: "custom", label: "Personalizado" },
];

export function DateFilter({ onChange }: Readonly<DateFilterProps>) {
  const [mode, setMode] = useState<FilterMode>("month");
  const [customStart, setCustomStart] = useState("");
  const [customEnd, setCustomEnd] = useState("");

  function handleModeChange(newMode: FilterMode) {
    setMode(newMode);

    if (newMode === "month") {
      const start = dayjs().startOf("month").format("YYYY-MM-DD");
      const end = dayjs().endOf("month").format("YYYY-MM-DD");
      onChange(start, end);
    }

    if (newMode === "year") {
      const start = dayjs().startOf("year").format("YYYY-MM-DD");
      const end = dayjs().endOf("year").format("YYYY-MM-DD");
      onChange(start, end);
    }
  }

  function applyCustom() {
    if (customStart && customEnd) {
      onChange(customStart, customEnd);
    }
  }

  return (
    <div className="flex flex-wrap items-center gap-3 justify-end mb-4">
      <Select
        value={mode}
        onValueChange={(val) => handleModeChange(val as FilterMode)}
        options={FILTER_OPTIONS}
        className="w-40"
      />

      {mode === "custom" && (
        <div className="flex items-center gap-2">
          <DatePicker
            value={customStart}
            onChange={setCustomStart}
            placeholder="Data inicial"
            className="w-36"
          />

          <span className="text-gray-500 text-sm font-medium">até</span>

          <DatePicker
            value={customEnd}
            onChange={setCustomEnd}
            placeholder="Data final"
            min={customStart}
            className="w-36"
          />

          <button
            type="button"
            onClick={applyCustom}
            disabled={!customStart || !customEnd}
            className="bg-blue-600 text-white px-3.5 h-10 rounded-lg text-sm font-medium hover:bg-blue-700 disabled:bg-gray-200 disabled:text-gray-400 disabled:cursor-not-allowed transition-colors shadow-sm shrink-0"
          >
            Aplicar
          </button>
        </div>
      )}
    </div>
  );
}
