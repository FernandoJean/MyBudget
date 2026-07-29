import { ReactNode, ComponentPropsWithoutRef } from "react";
import { cn } from "../../../utils/cn";

interface CardProps extends ComponentPropsWithoutRef<"div"> {
  children: ReactNode;
}

export function Card({ children, className, ...props }: Readonly<CardProps>) {
  return (
    <div
      {...props}
      className={cn(
        "bg-white rounded-2xl border border-gray-100 shadow-sm",
        className,
      )}
    >
      {children}
    </div>
  );
}

Card.Header = ({
  children,
  className,
}: {
  children: ReactNode;
  className?: string;
}) => (
  <div className={cn("p-6 border-b border-gray-50", className)}>{children}</div>
);

Card.Content = ({
  children,
  className,
}: {
  children: ReactNode;
  className?: string;
}) => <div className={cn("p-6", className)}>{children}</div>;

Card.Footer = ({
  children,
  className,
}: {
  children: ReactNode;
  className?: string;
}) => (
  <div className={cn("p-6 border-t border-gray-50", className)}>{children}</div>
);
