import { DailyVerse } from "../types";
import {
  CURATED_REFERENCES,
  getDayOfYear,
  getFallbackForToday,
  getTodayDateString,
  readCachedVerse,
  writeCachedVerse,
} from "../utils/dailyVerses";

const TRANSLATION_ID = "por_onbv";
const REQUEST_TIMEOUT_MS = 4000;

interface ChapterContentItem {
  type?: string;
  number?: number;
  content?: Array<string | { text?: string }>;
}

interface ChapterApiResponse {
  chapter?: {
    content?: ChapterContentItem[];
  };
}

function extractVerseText(
  data: ChapterApiResponse,
  verseNumber: number,
): string | null {
  const targetVerse = data.chapter?.content?.find(
    (item) => item.type === "verse" && item.number === verseNumber,
  );

  const extracted = targetVerse?.content
    ?.map((part) => (typeof part === "string" ? part : (part.text ?? "")))
    .join(" ")
    .replace(/\s+/g, " ")
    .trim();

  return extracted || null;
}

export async function getDailyVerse(): Promise<DailyVerse> {
  const today = getTodayDateString();
  const cached = readCachedVerse(today);
  if (cached) {
    return cached;
  }

  const ref = CURATED_REFERENCES[getDayOfYear() % CURATED_REFERENCES.length];
  const controller = new AbortController();
  const timeoutId = window.setTimeout(
    () => controller.abort(),
    REQUEST_TIMEOUT_MS,
  );

  try {
    const url = `https://bible.helloao.org/api/${TRANSLATION_ID}/${ref.book}/${ref.chapter}.json`;
    const response = await fetch(url, {
      signal: controller.signal,
      cache: "no-store",
    });

    if (!response.ok) {
      throw new Error(`HTTP ${response.status}`);
    }

    const data = (await response.json()) as ChapterApiResponse;
    const text = extractVerseText(data, ref.verse);

    if (!text) {
      throw new Error("Versículo não encontrado no retorno da API.");
    }

    const verseResult: DailyVerse = {
      reference: ref.label,
      text,
    };

    writeCachedVerse(today, verseResult, false);
    return verseResult;
  } catch {
    const fallback = getFallbackForToday();
    writeCachedVerse(today, fallback, true);
    return fallback;
  } finally {
    window.clearTimeout(timeoutId);
  }
}
