import { DailyVerse, CuratedReference } from "../types";

const VERSE_CACHE_KEY = "mybudget_daily_verse_v2";

export const FALLBACK_VERSES: ReadonlyArray<DailyVerse> = [
  {
    reference: "Pv 16:3",
    text: "Entregue seus planos a Deus e o esforço diário terá direção firme.",
  },
  {
    reference: "Pv 21:5",
    text: "Planejamento cuidadoso e constância conduzem a resultados sólidos.",
  },
  {
    reference: "Fp 4:19",
    text: "Confiança de que o cuidado de Deus supre o que é necessário.",
  },
  {
    reference: "Mt 6:21",
    text: "Onde está o que você valoriza, ali também fica o foco do coração.",
  },
  {
    reference: "Pv 13:11",
    text: "O que se constrói com calma e trabalho constante permanece.",
  },
  {
    reference: "1Tm 6:6",
    text: "Contentamento aliado à retidão já é grande ganho.",
  },
  {
    reference: "Sl 37:5",
    text: "Confie o seu caminho ao Senhor e deixe a direção com ele.",
  },
  {
    reference: "Is 41:10",
    text: "Não tema; há amparo, força e presença constante ao seu lado.",
  },
];

export const CURATED_REFERENCES: ReadonlyArray<CuratedReference> = [
  { book: "PRO", chapter: 16, verse: 3, label: "Pv 16:3" },
  { book: "PRO", chapter: 21, verse: 5, label: "Pv 21:5" },
  { book: "PHP", chapter: 4, verse: 19, label: "Fp 4:19" },
  { book: "MAT", chapter: 6, verse: 21, label: "Mt 6:21" },
  { book: "PRO", chapter: 13, verse: 11, label: "Pv 13:11" },
  { book: "PRO", chapter: 10, verse: 9, label: "Pv 10:9" },
  { book: "PRO", chapter: 15, verse: 22, label: "Pv 15:22" },
  { book: "PRO", chapter: 24, verse: 27, label: "Pv 24:27" },
  { book: "PRO", chapter: 28, verse: 20, label: "Pv 28:20" },
  { book: "ECC", chapter: 4, verse: 9, label: "Ec 4:9" },
  { book: "ECC", chapter: 5, verse: 10, label: "Ec 5:10" },
  { book: "LUK", chapter: 16, verse: 10, label: "Lc 16:10" },
  { book: "1TI", chapter: 6, verse: 6, label: "1Tm 6:6" },
  { book: "HEB", chapter: 13, verse: 5, label: "Hb 13:5" },
  { book: "PSA", chapter: 37, verse: 5, label: "Sl 37:5" },
  { book: "ISA", chapter: 41, verse: 10, label: "Is 41:10" },
  { book: "PSA", chapter: 23, verse: 1, label: "Sl 23:1" },
  { book: "PSA", chapter: 27, verse: 1, label: "Sl 27:1" },
  { book: "PSA", chapter: 27, verse: 14, label: "Sl 27:14" },
  { book: "PSA", chapter: 31, verse: 24, label: "Sl 31:24" },
  { book: "PSA", chapter: 34, verse: 8, label: "Sl 34:8" },
  { book: "PSA", chapter: 37, verse: 4, label: "Sl 37:4" },
  { book: "PSA", chapter: 37, verse: 7, label: "Sl 37:7" },
  { book: "PSA", chapter: 46, verse: 1, label: "Sl 46:1" },
  { book: "PSA", chapter: 46, verse: 10, label: "Sl 46:10" },
  { book: "PSA", chapter: 55, verse: 22, label: "Sl 55:22" },
  { book: "PSA", chapter: 62, verse: 5, label: "Sl 62:5" },
  { book: "PSA", chapter: 91, verse: 1, label: "Sl 91:1" },
  { book: "PSA", chapter: 118, verse: 24, label: "Sl 118:24" },
  { book: "PSA", chapter: 121, verse: 1, label: "Sl 121:1" },
  { book: "PSA", chapter: 121, verse: 2, label: "Sl 121:2" },
  { book: "PSA", chapter: 128, verse: 2, label: "Sl 128:2" },
  { book: "PSA", chapter: 143, verse: 8, label: "Sl 143:8" },
  { book: "PRO", chapter: 3, verse: 5, label: "Pv 3:5" },
  { book: "PRO", chapter: 3, verse: 6, label: "Pv 3:6" },
  { book: "PRO", chapter: 3, verse: 9, label: "Pv 3:9" },
  { book: "PRO", chapter: 4, verse: 7, label: "Pv 4:7" },
  { book: "PRO", chapter: 4, verse: 23, label: "Pv 4:23" },
  { book: "PRO", chapter: 4, verse: 26, label: "Pv 4:26" },
  { book: "PRO", chapter: 6, verse: 6, label: "Pv 6:6" },
  { book: "PRO", chapter: 11, verse: 24, label: "Pv 11:24" },
  { book: "PRO", chapter: 11, verse: 25, label: "Pv 11:25" },
  { book: "PRO", chapter: 14, verse: 15, label: "Pv 14:15" },
  { book: "PRO", chapter: 14, verse: 23, label: "Pv 14:23" },
  { book: "PRO", chapter: 16, verse: 9, label: "Pv 16:9" },
  { book: "PRO", chapter: 16, verse: 16, label: "Pv 16:16" },
  { book: "PRO", chapter: 17, verse: 22, label: "Pv 17:22" },
  { book: "PRO", chapter: 18, verse: 10, label: "Pv 18:10" },
  { book: "PRO", chapter: 20, verse: 7, label: "Pv 20:7" },
  { book: "PRO", chapter: 22, verse: 1, label: "Pv 22:1" },
  { book: "PRO", chapter: 22, verse: 7, label: "Pv 22:7" },
  { book: "PRO", chapter: 27, verse: 1, label: "Pv 27:1" },
  { book: "PRO", chapter: 27, verse: 17, label: "Pv 27:17" },
  { book: "ECC", chapter: 3, verse: 1, label: "Ec 3:1" },
  { book: "ECC", chapter: 4, verse: 10, label: "Ec 4:10" },
  { book: "ECC", chapter: 11, verse: 6, label: "Ec 11:6" },
  { book: "ISA", chapter: 26, verse: 3, label: "Is 26:3" },
  { book: "ISA", chapter: 30, verse: 15, label: "Is 30:15" },
  { book: "ISA", chapter: 40, verse: 29, label: "Is 40:29" },
  { book: "LAM", chapter: 3, verse: 22, label: "Lm 3:22" },
  { book: "LAM", chapter: 3, verse: 23, label: "Lm 3:23" },
  { book: "MAT", chapter: 6, verse: 24, label: "Mt 6:24" },
  { book: "MAT", chapter: 6, verse: 33, label: "Mt 6:33" },
  { book: "MAT", chapter: 7, verse: 7, label: "Mt 7:7" },
  { book: "JHN", chapter: 8, verse: 32, label: "Jo 8:32" },
  { book: "ROM", chapter: 15, verse: 13, label: "Rm 15:13" },
  { book: "GAL", chapter: 6, verse: 9, label: "Gl 6:9" },
];

export function getTodayDateString(): string {
  return new Date().toISOString().slice(0, 10);
}

export function getDayOfYear(date: Date = new Date()): number {
  const startOfYear = new Date(date.getFullYear(), 0, 0);
  const diffMs = date.getTime() - startOfYear.getTime();
  return Math.floor(diffMs / (1000 * 60 * 60 * 24));
}

export function getFallbackForToday(): DailyVerse {
  const index = getDayOfYear() % FALLBACK_VERSES.length;
  return FALLBACK_VERSES[index];
}

export function readCachedVerse(today: string): DailyVerse | null {
  try {
    const raw = localStorage.getItem(VERSE_CACHE_KEY);
    if (!raw) return null;

    const parsed = JSON.parse(raw) as {
      date?: string;
      verse?: DailyVerse;
      isFallback?: boolean;
    };

    if (
      parsed.date === today &&
      !parsed.isFallback &&
      parsed.verse?.text &&
      parsed.verse?.reference
    ) {
      return parsed.verse;
    }

    return null;
  } catch {
    return null;
  }
}

export function writeCachedVerse(
  today: string,
  verse: DailyVerse,
  isFallback: boolean,
): void {
  try {
    localStorage.setItem(
      VERSE_CACHE_KEY,
      JSON.stringify({ date: today, verse, isFallback }),
    );
  } catch {
    // Ignora falhas de quota/privacidade do localStorage
  }
}
