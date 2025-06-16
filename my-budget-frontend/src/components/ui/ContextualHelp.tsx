import { useState } from "react";
import { Info } from "lucide-react";

interface ContextualHelpProps {
  title: string;
  children: string;
}

export function ContextualHelp({
  title,
  children,
}: Readonly<ContextualHelpProps>) {
  const [isVisible, setIsVisible] = useState(false);

  return (
    <div className="relative inline-block">
      <button
        type="button"
        aria-describedby="tooltip"
        className="text-blue-600 cursor-pointer align-middle p-0 w-5 h-5 flex items-center justify-center"
        onMouseEnter={() => setIsVisible(true)}
        onMouseLeave={() => setIsVisible(false)}
        onFocus={() => setIsVisible(true)}
        onBlur={() => setIsVisible(false)}
      >
        <Info size={18} />
      </button>

      {isVisible && (
        <div
          id="tooltip"
          role="tooltip"
          className="absolute bottom-full left-1/2 mb-2 z-10"
          style={{ transform: "translateX(-50%)" }}
        >
          <div className="relative bg-white text-xs rounded shadow-xl p-2 min-w-[12rem] max-w-lg whitespace-pre-wrap break-words">
            <div className="text-gray-700">{children}</div>

            <div
              className="absolute top-full left-1/2 w-0 h-0 border-l-8 border-r-8 border-t-8 border-l-transparent border-r-transparent border-t-white"
              style={{ transform: "translateX(-50%)" }}
            ></div>
          </div>
        </div>
      )}
    </div>
  );
}
