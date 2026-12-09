import { useState, useEffect } from "react";
import { DailyVerse } from "../../types";
import { getDailyVerse } from "../../services/bibleService";

export function useDailyVerse() {
  const [verse, setVerse] = useState<DailyVerse | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    let active = true;

    void getDailyVerse()
      .then((data) => {
        if (active) {
          setVerse(data);
        }
      })
      .finally(() => {
        if (active) {
          setIsLoading(false);
        }
      });

    return () => {
      active = false;
    };
  }, []);

  return { verse, isLoading };
}
