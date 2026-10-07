import { useState, useCallback } from "react";
import { uploadAvatar as uploadAvatarApi } from "../../api/users";
import { useAuth } from "../../contexts/AuthContext";

export function useUploadAvatar() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const { token } = useAuth();

  const uploadAvatar = useCallback(
    async (file: File): Promise<boolean> => {
      if (!token) {
        setError("Sessão expirada. Faça login novamente.");
        return false;
      }

      setIsLoading(true);
      setError(null);

      try {
        await uploadAvatarApi(file, token);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao enviar a foto de perfil.",
        );
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [token],
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    uploadAvatar,
    isLoading,
    error,
    clearError,
  };
}
