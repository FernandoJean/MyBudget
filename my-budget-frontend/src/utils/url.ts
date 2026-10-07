import { API_BASE_URL } from "./constants";

export function buildQueryParams(
  params: Record<string, string | number | undefined | null>,
): string {
  const queryParams = new URLSearchParams();

  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== "") {
      queryParams.append(key, String(value));
    }
  });

  const queryString = queryParams.toString();
  return queryString ? `?${queryString}` : "";
}

export const getAvatarUrl = (
  userId?: string,
  avatarUrl?: string | null,
  cacheBuster?: number | string,
): string | null => {
  if (!avatarUrl || !userId) return null;

  if (avatarUrl.startsWith("http://") || avatarUrl.startsWith("https://")) {
    return avatarUrl;
  }

  const cleanBase = API_BASE_URL.replace(/\/+$/, "");
  const url = `${cleanBase}/v1/users/${userId}/avatar`;

  return cacheBuster ? `${url}?v=${cacheBuster}` : url;
};
