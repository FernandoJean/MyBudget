import * as SelectPrimitive from "@radix-ui/react-select";
import { Check, ChevronDown } from "lucide-react";
import { cn } from "../../../utils/cn";
import { forwardRef } from "react";

export type Option = {
  value: string | number;
  label: React.ReactNode;
};

export interface SelectProps extends Omit<
  React.ComponentPropsWithoutRef<typeof SelectPrimitive.Trigger>,
  "value" | "defaultValue" | "dir"
> {
  label?: string;
  error?: string;
  options?: Option[];
  value?: string;
  defaultValue?: string;
  placeholder?: string;
  onValueChange?: (value: string) => void;
  dir?: "ltr" | "rtl";
  name?: string;
  required?: boolean;
  compact?: boolean;
}

export const Select = forwardRef<HTMLButtonElement, SelectProps>(
  (
    {
      label,
      options,
      value,
      onValueChange,
      placeholder,
      error,
      children,
      className,
      dir,
      name,
      required,
      compact = false,
      ...props
    },
    ref,
  ) => {
    const rootProps = {
      value,
      onValueChange,
      dir,
      disabled: props.disabled,
      required,
      name,
    };

    return (
      <div className={cn("flex flex-col gap-1.5 w-full", className)}>
        {label && (
          <label
            className={cn(
              "font-medium ml-1",
              compact ? "text-xs text-gray-500" : "text-sm text-gray-700",
            )}
          >
            {label}
          </label>
        )}

        <SelectPrimitive.Root {...rootProps}>
          <SelectPrimitive.Trigger
            ref={ref}
            {...props}
            className={cn(
              "flex items-center justify-between w-full bg-white font-medium transition-all outline-none cursor-pointer",
              compact
                ? "h-9 px-3 py-1.5 border border-gray-200 text-xs rounded-lg hover:border-gray-300 focus:border-gray-400 focus:ring-2 focus:ring-gray-200/60"
                : "px-4 py-3 border-2 rounded-xl text-sm focus:ring-2 focus:ring-gray-300/50 focus:border-gray-400",
              error
                ? "border-danger focus:border-danger focus:ring-danger/20"
                : !compact && "border-gray-100 hover:border-gray-200",
              props.disabled && "opacity-50 cursor-not-allowed bg-gray-50",
            )}
          >
            <SelectPrimitive.Value
              placeholder={<span className="text-gray-400">{placeholder}</span>}
            />
            <SelectPrimitive.Icon>
              <ChevronDown
                size={compact ? 15 : 18}
                className="text-gray-400 shrink-0"
              />
            </SelectPrimitive.Icon>
          </SelectPrimitive.Trigger>

          <SelectPrimitive.Portal>
            <SelectPrimitive.Content
              className="relative z-50 overflow-hidden rounded-xl border border-gray-100 bg-white shadow-xl animate-in fade-in zoom-in-95"
              style={{ width: "var(--radix-select-trigger-width)" }}
              sideOffset={5}
              position="popper"
            >
              <SelectPrimitive.Viewport className="p-1">
                {options
                  ? options.map((opt) => (
                      <SelectPrimitive.Item
                        key={opt.value}
                        value={String(opt.value)}
                        className={cn(
                          "relative flex w-full cursor-pointer select-none items-center rounded-lg pl-8 pr-2 outline-none transition-colors hover:bg-gray-50 data-[state=checked]:bg-gray-50 text-gray-700",
                          compact ? "py-2 text-xs" : "py-2.5 text-sm",
                        )}
                      >
                        <SelectPrimitive.ItemIndicator className="absolute left-3 flex items-center justify-center">
                          <Check
                            size={compact ? 14 : 16}
                            className="text-primary"
                          />
                        </SelectPrimitive.ItemIndicator>
                        <SelectPrimitive.ItemText>
                          {opt.label}
                        </SelectPrimitive.ItemText>
                      </SelectPrimitive.Item>
                    ))
                  : children}
              </SelectPrimitive.Viewport>
            </SelectPrimitive.Content>
          </SelectPrimitive.Portal>
        </SelectPrimitive.Root>

        {error && (
          <span className="text-[10px] text-danger font-bold ml-1 animate-in fade-in slide-in-from-top-1">
            {error}
          </span>
        )}
      </div>
    );
  },
);

Select.displayName = "Select";
