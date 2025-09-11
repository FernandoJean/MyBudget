import { ButtonProps } from "../../types";

export function Button({
  children,
  variant = "primary",
  ...props
}: Readonly<ButtonProps>) {
  let style = "";

  switch (variant) {
    case "secondary":
      style = "bg-gray-200 text-gray-900 hover:bg-gray-300";
      break;
    case "danger":
      style = "bg-red-600 text-white hover:bg-red-500";
      break;
    default:
      style = "bg-gray-800 text-white hover:bg-gray-700";
  }

  return (
    <button
      {...props}
      className={`px-4 py-2 rounded-md font-medium transition ${style}`}
    >
      {children}
    </button>
  );
}
