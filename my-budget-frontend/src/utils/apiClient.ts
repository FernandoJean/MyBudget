// src/utils/apiClient.ts

export async function authenticatedFetch(url: string, options: RequestInit = {}): Promise<Response> {
  // Busca o token que salvamos no AuthContext / LocalStorage durante o login
  const token = localStorage.getItem("@MyBudget:token");

  // Instancia e mescla os headers existentes com o de Autenticação
  const headers = new Headers(options.headers);
  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  // Retorna o fetch padrão do navegador embrulhado com o Header injetado
  return fetch(url, {
    ...options,
    headers,
  });
}