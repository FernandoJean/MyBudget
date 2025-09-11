import { TextareaProps } from "../../types";

export function Textarea({ ...props }: Readonly<TextareaProps>) {
  return (
    <textarea
      {...props}
      className="block w-full rounded border border-gray-300 p-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
      rows={3}
    />
  );
}
