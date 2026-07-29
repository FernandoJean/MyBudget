import { FormFieldProps } from "../../../types";

export function FormField({
  label,
  id,
  children,
  className = "",
}: Readonly<FormFieldProps>) {
  return (
    <div className={`flex flex-col space-y-1.5 ${className}`}>
      {label && (
        <label htmlFor={id} className="text-sm font-semibold text-gray-700">
          {label}
        </label>
      )}
      {children}
    </div>
  );
}
