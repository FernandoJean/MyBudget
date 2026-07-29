import { useState, useId } from "react";
import { Info } from "lucide-react";
import { ContextualHelpProps } from "../../../types";

export function ContextualHelp({ description }: Readonly<ContextualHelpProps>) {
  const [isVisible, setIsVisible] = useState(false);
  const tooltipId = useId();

  if (!description) return null;

  return (
    <div className="relative inline-flex items-center">
      <button
        type="button"
        aria-describedby={isVisible ? tooltipId : undefined}
        className="text-gray-400 hover:text-purple-600 transition-colors p-0.5 rounded-full outline-none focus-visible:ring-2 focus-visible:ring-purple-500/30 cursor-pointer"
        onMouseEnter={() => setIsVisible(true)}
        onMouseLeave={() => setIsVisible(false)}
        onFocus={() => setIsVisible(true)}
        onBlur={() => setIsVisible(false)}
      >
        <Info size={16} />
      </button>

      {isVisible && (
        <div
          id={tooltipId}
          role="tooltip"
          className="absolute bottom-full left-1/2 -translate-x-1/2 mb-2 z-30 animate-in fade-in zoom-in-95 duration-150 pointer-events-none"
        >
          <div className="relative bg-gray-900 text-white text-xs font-medium rounded-lg shadow-xl px-3 py-2 min-w-[10rem] max-w-xs whitespace-pre-wrap break-words text-center">
            {description}
            <div className="absolute top-full left-1/2 -translate-x-1/2 -mt-1 w-2 h-2 bg-gray-900 rotate-45 rounded-xs" />
          </div>
        </div>
      )}
    </div>
  );
}
