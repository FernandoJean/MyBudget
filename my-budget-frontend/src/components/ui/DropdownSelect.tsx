import { useState, useEffect, useRef } from "react";
import { ChevronDown } from "lucide-react";
import { DropdownSelectProps } from "../../types";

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
      className={`relative ${fullWidth ? "w-full h-full" : ""} ${className}`}
    >
      <button
        onClick={() => {
          if (!disabled) setOpen(!open);
        }}
        disabled={disabled}
        className={`flex items-center justify-between w-full h-full px-4 py-2 font-semibold focus:outline-none ${buttonClassName} ${
          disabled ? "opacity-50 cursor-not-allowed" : ""
        }`}
      >
        <span>{selected?.label}</span>
        <ChevronDown size={16} className="ml-2 text-gray-600" />
      </button>

      {open && !disabled && (
        <ul
          className="absolute z-10 top-full left-0 w-full bg-white shadow-md border border-gray-200 text-gray-900"
          style={{ boxSizing: "border-box" }}
        >
          {options.map((option) => (
            <li key={String(option.value)}>
              <button
                onClick={() => {
                  onChange(option.value);
                  setOpen(false);
                }}
                className="w-full text-left px-4 py-2 hover:bg-gray-100 text-gray-900"
              >
                {option.label}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
