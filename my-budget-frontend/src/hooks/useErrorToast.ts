import { useEffect } from "react";
import toast from "react-hot-toast";

export function useErrorToast(
  error: string | null | undefined,
  clearError?: () => void,
) {
  useEffect(() => {
    if (error) {
      toast.error(error);
      clearError?.();
    }
  }, [error, clearError]);
}
