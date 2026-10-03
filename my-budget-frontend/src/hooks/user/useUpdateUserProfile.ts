import { useState, useCallback } from "react";
import { updateUserProfile as updateUserProfileApi } from "../../api/users";
import { useAuth } from "../../contexts/AuthContext";
import { UpdateUserProfileInput, UserProfileResponse } from "../../types";

export function useUpdateUserProfile() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const { token, updateUser } = useAuth();

  const updateUserProfile = useCallback(
    async (data: UpdateUserProfileInput): Promise<UserProfileResponse | null> => {
      if (!token) {
        setError("Sessão expirada. Faça login novamente.");
        return null;
      }

      setIsLoading(true);
      setError(null);

      try {
        const updatedUser = await updateUserProfileApi(data, token);

        if (updateUser) {
          updateUser(updatedUser);
        }

        return updatedUser;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar dados do perfil."
        );
        return null;
      } finally {
        setIsLoading(false);
      }
    },
    [token, updateUser]
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    updateUserProfile,
    isLoading,
    error,
    clearError,
  };
}