import { ReactNode } from "react";

export interface ChipProps {
  label: ReactNode;
  tooltip?: string;
  className?: string;
}

export function Chip({ label, tooltip, className = "" }: Readonly<ChipProps>) {
  return (
    <div className="relative group inline-flex items-center">
      <span
        className={`inline-block px-2.5 py-1 text-xs font-medium rounded-md transition-colors cursor-default ${className}`.trim()}
      >
        {label}
      </span>

      {tooltip && (
        <div className="absolute bottom-full left-1/2 -translate-x-1/2 mb-1.5 hidden group-hover:flex flex-col items-center z-30 pointer-events-none animate-in fade-in-0 zoom-in-95 duration-150">
          <div className="bg-gray-900 text-white text-[11px] font-medium py-1 px-2.5 rounded-md shadow-md whitespace-nowrap">
            {tooltip}
          </div>
          <div className="w-2 h-2 -mt-1 bg-gray-900 rotate-45 rounded-[1px]" />
        </div>
      )}
    </div>
  );
}
