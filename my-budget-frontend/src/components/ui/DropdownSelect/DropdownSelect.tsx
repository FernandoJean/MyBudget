import { useState, useEffect, useRef, useCallback } from "react";
import { createPortal } from "react-dom";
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
  const buttonRef = useRef<HTMLButtonElement>(null);
  const menuRef = useRef<HTMLUListElement>(null);

  const [coords, setCoords] = useState<{
    top: number;
    left: number;
    minWidth: number;
  }>({
    top: 0,
    left: 0,
    minWidth: 0,
  });

  const selected = options.find((o) => o.value === value);

  const updateCoords = useCallback(() => {
    if (buttonRef.current) {
      const rect = buttonRef.current.getBoundingClientRect();
      setCoords({
        top: rect.bottom + 4,
        left: rect.left,
        minWidth: rect.width,
      });
    }
  }, []);

  const toggleDropdown = () => {
    if (disabled) return;

    if (!open) {
      updateCoords();
    }
    setOpen((prev) => !prev);
  };

  useEffect(() => {
    function handleClickOutside(event: MouseEvent) {
      const target = event.target as Node;
      if (
        buttonRef.current &&
        !buttonRef.current.contains(target) &&
        menuRef.current &&
        !menuRef.current.contains(target)
      ) {
        setOpen(false);
      }
    }

    function handleScrollOrResize() {
      if (open) {
        updateCoords();
      }
    }

    if (open) {
      document.addEventListener("mousedown", handleClickOutside);
      window.addEventListener("scroll", handleScrollOrResize, true);
      window.addEventListener("resize", handleScrollOrResize);
    }

    return () => {
      document.removeEventListener("mousedown", handleClickOutside);
      window.removeEventListener("scroll", handleScrollOrResize, true);
      window.removeEventListener("resize", handleScrollOrResize);
    };
  }, [open, updateCoords]);

  return (
    <div
      className={`relative rounded-lg ${fullWidth ? "w-full h-full" : ""} ${className}`}
    >
      <button
        ref={buttonRef}
        type="button"
        onClick={toggleDropdown}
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

      {open &&
        !disabled &&
        createPortal(
          <ul
            ref={menuRef}
            style={{
              position: "fixed",
              top: `${coords.top}px`,
              left: `${coords.left}px`,
              minWidth: `${coords.minWidth}px`,
              zIndex: 9999,
            }}
            className="bg-white shadow-xl rounded-xl border border-gray-100 py-1 text-gray-800 animate-in fade-in-0 zoom-in-95 duration-100 overflow-hidden"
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
          </ul>,
          document.body,
        )}
    </div>
  );
}
