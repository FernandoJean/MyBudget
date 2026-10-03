// src/utils/masks.ts

/**
 * Aplica a máscara de telefone brasileira dinamicamente enquanto o usuário digita.
 * Suporta fixo (10 dígitos) e celular (11 dígitos).
 * Exemplos:
 * - "31"          -> "(31"
 * - "319"         -> "(31) 9"
 * - "3199999"     -> "(31) 9999-"
 * - "31999999999"  -> "(31) 99999-9999"
 */
export function formatPhone(value: string | null | undefined): string {
  if (!value) return "";

  // Remove tudo que não for dígito e limita a 11 números
  const digits = value.replace(/\D/g, "").slice(0, 11);

  if (digits.length === 0) return "";
  if (digits.length <= 2) return `(${digits}`;
  if (digits.length <= 6) return `(${digits.slice(0, 2)}) ${digits.slice(2)}`;
  if (digits.length <= 10) {
    return `(${digits.slice(0, 2)}) ${digits.slice(2, 6)}-${digits.slice(6)}`;
  }

  // 11 dígitos (Celular com 9 dígitos)
  return `(${digits.slice(0, 2)}) ${digits.slice(2, 7)}-${digits.slice(7)}`;
}

/**
 * Remove todos os caracteres não numéricos para enviar o dado limpo para o backend.
 * Exemplo: "(31) 99999-9999" -> "31999999999"
 */
export function unformatPhone(value: string | null | undefined): string | null {
  if (!value) return null;

  const digits = value.replace(/\D/g, "");
  return digits.length > 0 ? digits : null;
}