import { useId, useState } from "react";
import { cn } from "../../../utils/cn";
import { Eye, EyeOff } from "lucide-react";
import { InputProps } from "../../../types";

export function Input({
  label,
  error,
  className,
  id,
  type,
  ...props
}: Readonly<InputProps>) {
  const reactId = useId();
  const inputId = id || reactId;

  const [showPassword, setShowPassword] = useState(false);
  const isPassword = type === "password";
  const currentType = isPassword && showPassword ? "text" : type;

  return (
    <div className="flex flex-col gap-1.5 w-full">
      {label && (
        <label
          htmlFor={inputId}
          className="text-sm font-medium text-gray-700 text-left cursor-pointer"
        >
          {label}
        </label>
      )}

      <div className="relative">
        <input
          id={inputId}
          type={currentType}
          className={cn(
            "w-full px-3 py-2 bg-white border border-gray-300 rounded-md shadow-sm transition-all",
            "placeholder:text-gray-400 text-sm outline-none",
            "focus:ring-2 focus:ring-gray-300/50 focus:border-gray-400",
            "disabled:bg-gray-50 disabled:text-gray-500 disabled:cursor-not-allowed",
            isPassword && "pr-10",
            error && "border-red-500 focus:ring-red-500",
            className,
          )}
          {...props}
        />

        {isPassword && (
          <button
            type="button"
            onClick={() => setShowPassword(!showPassword)}
            className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-600 transition-colors focus:outline-none"
            tabIndex={-1}
          >
            {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
          </button>
        )}
      </div>

      {error && (
        <span className="text-xs text-red-500 text-left font-medium animate-in fade-in slide-in-from-top-1">
          {error}
        </span>
      )}
    </div>
  );
}
