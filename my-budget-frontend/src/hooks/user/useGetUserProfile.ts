import { useState, useCallback, useEffect } from "react";
import { getUserProfile as getUserProfileApi } from "../../api/users";
import { useAuth } from "../../contexts/AuthContext";
import { UserProfileResponse } from "../../types";

export function useGetUserProfile() {
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { token, updateUser } = useAuth();

  const fetchProfile = useCallback(async (): Promise<UserProfileResponse | null> => {
    if (!token) {
      setError("Sessão expirada. Faça login novamente.");
      setIsLoading(false);
      return null;
    }

    setIsLoading(true);
    setError(null);

    try {
      const data = await getUserProfileApi(token);

      if (updateUser) {
        updateUser(data);
      }

      return data;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao carregar o perfil."
      );
      return null;
    } finally {
      setIsLoading(false);
    }
  }, [token, updateUser]);

  useEffect(() => {
    fetchProfile();
  }, [fetchProfile]);

  return {
    fetchProfile,
    isLoading,
    error,
  };
}