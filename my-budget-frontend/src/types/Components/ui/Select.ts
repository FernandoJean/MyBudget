// --- TIPAGENS ---
export type Option = {
  value: string | number;
  label: string;
};

export interface SelectProps extends Omit<
  React.SelectHTMLAttributes<HTMLSelectElement>,
  "value" | "defaultValue" | "onValueChange" | "dir" | "onChange" // <-- Adicionamos onChange aqui!
> {
  label?: string;
  error?: string;
  options?: Option[];
  value?: string;
  defaultValue?: string;
  placeholder?: string;
  onValueChange?: (value: string) => void;
  dir?: "ltr" | "rtl";
}
