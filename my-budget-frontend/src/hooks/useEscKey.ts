import { useEffect } from "react";

export function useEscKey(onEsc: () => void, enabled = true) {
  useEffect(() => {
    if (!enabled) return;

    const handleKey = (e: KeyboardEvent) => {
      if (e.key === "Escape" || e.key === "Esc") {
        onEsc();
      }
    };

    document.addEventListener("keydown", handleKey);
    return () => {
      document.removeEventListener("keydown", handleKey);
    };
  }, [onEsc, enabled]);
}
