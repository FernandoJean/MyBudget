import { useState, useEffect, useRef } from "react";
import { ChevronDown } from "lucide-react";
import { DropdownSelectProps } from "../../../types";

export function DropdownSelect<T extends string | number>({
  value,
  onChange,
  options,
  className = "",
  buttonClassName = "",
  fullWidth = true,
  disabled = false,
}: Readonly<DropdownSelectProps<T>>) {
  const [open, setOpen] = useState(false);
  const dropdownRef = useRef<HTMLDivElement>(null);

  const selected = options.find((o) => o.value === value);

  useEffect(() => {
    function handleClickOutside(event: MouseEvent) {
      if (
        dropdownRef.current &&
        !dropdownRef.current.contains(event.target as Node)
      ) {
        setOpen(false);
      }
    }

    if (open) {
      document.addEventListener("mousedown", handleClickOutside);
    }

    return () => {
      document.removeEventListener("mousedown", handleClickOutside);
    };
  }, [open]);

  return (
    <div
      ref={dropdownRef}
      className={`relative rounded-lg ${fullWidth ? "w-full h-full" : ""} ${className}`}
    >
      <button
        type="button"
        onClick={() => {
          if (!disabled) setOpen(!open);
        }}
        disabled={disabled}
        aria-expanded={open}
        className={`flex items-center justify-between w-full h-full px-3 py-1.5 font-medium rounded-lg transition-colors focus:outline-none ${buttonClassName} ${
          disabled ? "opacity-50 cursor-not-allowed" : "cursor-pointer"
        }`}
      >
        <span>{selected?.label}</span>
        <ChevronDown
          size={16}
          className={`ml-2 opacity-70 transition-transform duration-200 ${
            open ? "rotate-180" : ""
          }`}
        />
      </button>

      {open && !disabled && (
        <ul
          style={{ top: "calc(100% + 8px)" }}
          className="absolute z-20 left-0 w-full min-w-[max-content] bg-white shadow-xl rounded-xl border border-gray-100 py-1 text-gray-800 animate-in fade-in-0 zoom-in-95 duration-100 overflow-hidden"
        >
          {options.map((option) => {
            const isSelected = option.value === value;
            return (
              <li key={String(option.value)}>
                <button
                  type="button"
                  onClick={() => {
                    onChange(option.value);
                    setOpen(false);
                  }}
                  className={`w-full text-left px-3 py-2 text-sm transition-colors hover:bg-gray-50 cursor-pointer ${
                    isSelected
                      ? "font-semibold text-purple-600 bg-purple-50/60"
                      : "text-gray-700"
                  }`}
                >
                  {option.label}
                </button>
              </li>
            );
          })}
        </ul>
      )}
    </div>
  );
}
