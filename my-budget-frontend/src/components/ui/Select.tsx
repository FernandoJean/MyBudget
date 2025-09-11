import { SelectProps } from "../../types";

export function Select({ children, options, ...props }: Readonly<SelectProps>) {
  return (
    <select
      {...props}
      className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
    >
      {options
        ? options.map((opt) => (
            <option key={opt.value} value={opt.value}>
              {opt.label}
            </option>
          ))
        : children}
    </select>
  );
}
