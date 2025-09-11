import { ReactNode, SelectHTMLAttributes } from "react";

export type Option = {
  value: string;
  label: string;
};

export interface SelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
  children?: ReactNode;
  options?: Option[];
}
