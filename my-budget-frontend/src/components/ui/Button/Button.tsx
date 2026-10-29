import { ButtonProps } from "../../../types";
import { cn } from "../../../utils/cn";

const variantStyles = {
  primary: "bg-gray-800 text-white hover:bg-gray-700",
  secondary: "bg-gray-200 text-gray-900 hover:bg-gray-300",
  danger: "bg-red-600 text-white hover:bg-red-500",
};

export function Button({
  children,
  variant = "primary",
  type = "button",
  className,
  isLoading,
  disabled,
  ...props
}: Readonly<ButtonProps>) {
  return (
    <button
      type={type}
      {...props}
      disabled={disabled || isLoading}
      className={cn(
        "px-4 py-2 rounded-xl font-medium transition active:scale-95", // <--- Alterado de rounded-md para rounded-xl
        "disabled:opacity-50 disabled:pointer-events-none flex items-center justify-center gap-2",
        variantStyles[variant],
        className,
      )}
    >
      {isLoading ? (
        <div className="h-4 w-4 animate-spin rounded-full border-2 border-current border-t-transparent" />
      ) : null}
      {children}
    </button>
  );
}
