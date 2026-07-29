import { memo, useState, useRef, useEffect, useMemo } from "react";
import {
  Calendar as CalendarIcon,
  ChevronLeft,
  ChevronRight,
  X,
} from "lucide-react";

export interface DatePickerProps {
  value?: string; // Formato esperado pelo form: "YYYY-MM-DD"
  onChange: (date: string) => void;
  placeholder?: string;
  min?: string; // Formato "YYYY-MM-DD"
  error?: boolean;
  disabled?: boolean;
  className?: string;
  id?: string;
}

const MONTHS = [
  "Janeiro",
  "Fevereiro",
  "Março",
  "Abril",
  "Maio",
  "Junho",
  "Julho",
  "Agosto",
  "Setembro",
  "Outubro",
  "Novembro",
  "Dezembro",
];

const WEEKDAYS = ["Dom", "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb"];

export const DatePicker = memo(
  ({
    value,
    onChange,
    placeholder = "Selecione uma data",
    min,
    error,
    disabled,
    className = "",
    id,
  }: DatePickerProps) => {
    const [isOpen, setIsOpen] = useState(false);
    const containerRef = useRef<HTMLDivElement>(null);

    const selectedDate = useMemo(() => {
      if (!value) return null;
      const [year, month, day] = value.split("-").map(Number);
      return new Date(year, month - 1, day);
    }, [value]);

    const [viewDate, setViewDate] = useState(() => selectedDate ?? new Date());

    const minDate = useMemo(() => {
      if (!min) return null;
      const [year, month, day] = min.split("-").map(Number);
      return new Date(year, month - 1, day);
    }, [min]);

    useEffect(() => {
      function handleClickOutside(event: MouseEvent) {
        if (
          containerRef.current &&
          !containerRef.current.contains(event.target as Node)
        ) {
          setIsOpen(false);
        }
      }
      document.addEventListener("mousedown", handleClickOutside);
      return () =>
        document.removeEventListener("mousedown", handleClickOutside);
    }, []);

    const handlePrevMonth = (e: React.MouseEvent) => {
      e.stopPropagation();
      setViewDate(new Date(viewDate.getFullYear(), viewDate.getMonth() - 1, 1));
    };

    const handleNextMonth = (e: React.MouseEvent) => {
      e.stopPropagation();
      setViewDate(new Date(viewDate.getFullYear(), viewDate.getMonth() + 1, 1));
    };

    const calendarDays = useMemo(() => {
      const year = viewDate.getFullYear();
      const month = viewDate.getMonth();

      const firstDayOfWeek = new Date(year, month, 1).getDay();
      const totalDaysInMonth = new Date(year, month + 1, 0).getDate();

      const days: Array<{
        id: string;
        day: number;
        dateString: string;
        isCurrentMonth: boolean;
        isDisabled: boolean;
      }> = [];

      for (let i = 0; i < firstDayOfWeek; i++) {
        days.push({
          id: `empty-leading-${year}-${month}-${i}`,
          day: 0,
          dateString: "",
          isCurrentMonth: false,
          isDisabled: true,
        });
      }

      for (let day = 1; day <= totalDaysInMonth; day++) {
        const isoMonth = String(month + 1).padStart(2, "0");
        const isoDay = String(day).padStart(2, "0");
        const dateString = `${year}-${isoMonth}-${isoDay}`;

        let isDisabled = false;
        if (minDate) {
          const dateCompare = new Date(year, month, day).getTime();
          const minCompare = new Date(
            minDate.getFullYear(),
            minDate.getMonth(),
            minDate.getDate(),
          ).getTime();
          if (dateCompare < minCompare) isDisabled = true;
        }

        days.push({
          id: dateString,
          day,
          dateString,
          isCurrentMonth: true,
          isDisabled,
        });
      }

      return days;
    }, [viewDate, minDate]);

    const handleSelectDay = (dateString: string) => {
      onChange(dateString);
      setIsOpen(false);
    };

    const handleClear = (e: React.MouseEvent) => {
      e.stopPropagation();
      onChange("");
    };

    // Formata o valor amigável para exibição (ex: 16/05/2026)
    const formattedDisplay = selectedDate
      ? `${String(selectedDate.getDate()).padStart(2, "0")}/${String(selectedDate.getMonth() + 1).padStart(2, "0")}/${selectedDate.getFullYear()}`
      : "";

    return (
      <div ref={containerRef} className={`relative w-full ${className}`}>
        <div
          className={`
            w-full h-10 px-3 bg-white border rounded-lg text-sm flex items-center justify-between
            transition-all duration-200
            ${
              error
                ? "border-danger focus-within:ring-2 focus-within:ring-danger/20"
                : "border-gray-200 hover:border-gray-300 focus-within:border-purple-600 focus-within:ring-2 focus-within:ring-purple-500/20"
            }
            ${disabled ? "bg-gray-50 text-gray-400 cursor-not-allowed" : ""}
          `}
        >
          <button
            id={id}
            type="button"
            disabled={disabled}
            onClick={() => setIsOpen((prev) => !prev)}
            className="flex-1 flex items-center gap-2.5 truncate h-full text-left outline-none cursor-pointer disabled:cursor-not-allowed"
          >
            <CalendarIcon
              size={16}
              className={error ? "text-danger" : "text-purple-600"}
            />
            <span
              className={
                formattedDisplay ? "text-gray-800 font-medium" : "text-gray-400"
              }
            >
              {formattedDisplay || placeholder}
            </span>
          </button>

          {/* Botão Semântico de Limpar Data */}
          {value && !disabled && (
            <button
              type="button"
              onClick={handleClear}
              aria-label="Limpar data selecionada"
              className="p-1 hover:bg-gray-100 rounded-full text-gray-400 hover:text-gray-600 transition-colors outline-none focus:ring-2 focus:ring-purple-500/20 cursor-pointer"
            >
              <X size={14} />
            </button>
          )}
        </div>

        {isOpen && (
          <div className="absolute top-full left-0 mt-2 z-50 p-4 bg-white border border-gray-100 rounded-2xl shadow-xl w-[280px] animate-in fade-in zoom-in-95 duration-150">
            <div className="flex items-center justify-between mb-3">
              <span className="text-sm font-bold text-gray-800">
                {MONTHS[viewDate.getMonth()]} {viewDate.getFullYear()}
              </span>
              <div className="flex items-center gap-1">
                <button
                  type="button"
                  onClick={handlePrevMonth}
                  className="p-1 hover:bg-gray-100 rounded-lg text-gray-600 transition-colors"
                >
                  <ChevronLeft size={16} />
                </button>
                <button
                  type="button"
                  onClick={handleNextMonth}
                  className="p-1 hover:bg-gray-100 rounded-lg text-gray-600 transition-colors"
                >
                  <ChevronRight size={16} />
                </button>
              </div>
            </div>

            <div className="grid grid-cols-7 gap-1 text-center mb-1">
              {WEEKDAYS.map((day) => (
                <span
                  key={day}
                  className="text-[11px] font-semibold text-gray-400"
                >
                  {day}
                </span>
              ))}
            </div>

            <div className="grid grid-cols-7 gap-1">
              {calendarDays.map((item) => {
                if (!item.isCurrentMonth) {
                  return <div key={item.id} className="h-8" />;
                }

                const isSelected = value === item.dateString;

                return (
                  <button
                    key={item.id}
                    type="button"
                    disabled={item.isDisabled}
                    onClick={() => handleSelectDay(item.dateString)}
                    className={`
                      h-8 w-8 text-xs font-medium rounded-lg flex items-center justify-center transition-all
                      ${
                        isSelected
                          ? "bg-purple-600 text-white shadow-md shadow-purple-200 font-bold"
                          : "text-gray-700 hover:bg-purple-50 hover:text-purple-600"
                      }
                      ${
                        item.isDisabled
                          ? "text-gray-300 hover:bg-transparent hover:text-gray-300 cursor-not-allowed opacity-50"
                          : "cursor-pointer"
                      }
                    `}
                  >
                    {item.day}
                  </button>
                );
              })}
            </div>
          </div>
        )}
      </div>
    );
  },
);

DatePicker.displayName = "DatePicker";
