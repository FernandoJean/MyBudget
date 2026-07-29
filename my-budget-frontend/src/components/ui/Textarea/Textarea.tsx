import { useId } from "react";
import { cn } from "../../../utils/cn";
import { TextareaProps } from "../../../types";

export function Textarea({
  label,
  error,
  className,
  id,
  ...props
}: Readonly<TextareaProps>) {
  const reactId = useId();
  const textareaId = id || reactId;

  return (
    <div className="flex flex-col gap-1.5 w-full">
      {label && (
        <label
          htmlFor={textareaId}
          className="text-sm font-medium text-gray-700 text-left cursor-pointer"
        >
          {label}
        </label>
      )}

      <textarea
        id={textareaId}
        className={cn(
          "w-full px-3 py-2 bg-white border border-gray-300 rounded-md shadow-sm transition-all",
          "placeholder:text-gray-400 text-sm outline-none min-h-[100px] resize-y",
          "focus:ring-2 focus:ring-gray-300/50 focus:border-gray-400",
          "disabled:bg-gray-50 disabled:text-gray-500 disabled:cursor-not-allowed",
          error && "border-red-500 focus:ring-red-500 focus:border-red-500",
          className,
        )}
        {...props}
      />

      {error && (
        <span className="text-xs text-red-500 text-left font-medium animate-in fade-in slide-in-from-top-1">
          {error}
        </span>
      )}
    </div>
  );
}
