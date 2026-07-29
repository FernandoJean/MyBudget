import { ReactNode } from "react";
import { cn } from "../../../utils/cn";

export interface BadgeProps {
  children: ReactNode;
  variant?: "default" | "success" | "danger" | "warning";
  className?: string;
}

export function Badge({
  children,
  variant = "default",
  className,
}: Readonly<BadgeProps>) {
  const baseStyle =
    "inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium";

  const variants = {
    default: "bg-gray-100 text-gray-700",
    success: "bg-green-100 text-green-700",
    danger: "bg-red-100 text-red-700",
    warning: "bg-yellow-100 text-yellow-700",
  };

  return (
    <span className={cn(baseStyle, variants[variant], className)}>
      {children}
    </span>
  );
}
