import { useState, useId } from "react";
import { Info } from "lucide-react";
import { ContextualHelpProps } from "../../../types";

export function ContextualHelp({
  description,
  color,
}: Readonly<ContextualHelpProps>) {
  const [isVisible, setIsVisible] = useState(false);
  const [isHovered, setIsHovered] = useState(false);
  const tooltipId = useId();

  if (!description) return null;

  const iconStyle = isHovered && color ? { color } : undefined;

  return (
    <div className="relative inline-flex items-center">
      <button
        type="button"
        aria-describedby={isVisible ? tooltipId : undefined}
        style={iconStyle}
        className={`transition-colors p-0.5 rounded-full outline-none cursor-pointer ${
          !isHovered || !color
            ? "text-gray-400 hover:text-purple-600 focus-visible:ring-purple-500/30"
            : "focus-visible:ring-2"
        }`}
        onMouseEnter={() => {
          setIsVisible(true);
          setIsHovered(true);
        }}
        onMouseLeave={() => {
          setIsVisible(false);
          setIsHovered(false);
        }}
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
