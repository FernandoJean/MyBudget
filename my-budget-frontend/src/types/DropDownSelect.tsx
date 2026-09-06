import { ReactNode } from "react";

export interface DropdownOption<T> {
  value: T;
  label: ReactNode;
}

export interface DropdownSelectProps<T> {
  value: T;
  onChange: (newValue: T) => void;
  options: DropdownOption<T>[];
  className?: string;
  buttonClassName?: string;
  fullWidth?: boolean;
  disabled?: boolean;
}
