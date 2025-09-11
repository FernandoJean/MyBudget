import { FormFieldProps } from "../../types";

export function FormField({
  label,
  id,
  children,
  className = "",
}: Readonly<FormFieldProps>) {
  return (
    <div className={`flex flex-col space-y-1 ${className}`}>
      <label htmlFor={id} className="font-semibold text-gray-700">
        {label}
      </label>
      {children}
    </div>
  );
}
