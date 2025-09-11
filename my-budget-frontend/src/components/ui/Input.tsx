import { InputProps } from "../../types";

export function Input({ className = "", ...props }: Readonly<InputProps>) {
  return (
    <input
      className={`w-full border border-gray-300 rounded p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500 ${className}`}
      {...props}
    />
  );
}
