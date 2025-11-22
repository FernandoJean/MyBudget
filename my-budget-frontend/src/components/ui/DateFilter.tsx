import { useState } from "react";
import dayjs from "dayjs";
import { DateFilterProps } from "../../types";
import { Select } from "..";

export function DateFilter({ onChange }: Readonly<DateFilterProps>) {
  const [mode, setMode] = useState<"month" | "year" | "custom">("month");
  const [customStart, setCustomStart] = useState("");
  const [customEnd, setCustomEnd] = useState("");

  function handleModeChange(newMode: typeof mode) {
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
    <div className="flex items-center gap-3 justify-end mb-4">
      <Select
        value={mode}
        onChange={(e) => handleModeChange(e.target.value as any)}
        options={[
          { value: "month", label: "Mês atual" },
          { value: "year", label: "Ano atual" },
          { value: "custom", label: "Personalizado" },
        ]}
      />

      {mode === "custom" && (
        <div className="flex items-center gap-2">
          <input
            type="date"
            value={customStart}
            onChange={(e) => setCustomStart(e.target.value)}
            className="border rounded-lg px-2 py-1 text-sm"
          />

          <span className="text-gray-500 text-sm">até</span>

          <input
            type="date"
            value={customEnd}
            onChange={(e) => setCustomEnd(e.target.value)}
            className="border rounded-lg px-2 py-1 text-sm"
          />

          <button
            onClick={applyCustom}
            className="bg-blue-600 text-white px-3 py-1.5 rounded-lg text-sm hover:bg-blue-700"
          >
            Aplicar
          </button>
        </div>
      )}
    </div>
  );
}
