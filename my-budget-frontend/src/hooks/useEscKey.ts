import { useEffect, useRef } from "react";

export function useEscKey(onEsc: () => void, enabled = true) {
  const onEscRef = useRef(onEsc);

  useEffect(() => {
    onEscRef.current = onEsc;
  }, [onEsc]);

  useEffect(() => {
    if (!enabled) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape" || event.key === "Esc") {
        onEscRef.current();
      }
    };

    document.addEventListener("keydown", handleKeyDown);
    return () => {
      document.removeEventListener("keydown", handleKeyDown);
    };
  }, [enabled]);
}
