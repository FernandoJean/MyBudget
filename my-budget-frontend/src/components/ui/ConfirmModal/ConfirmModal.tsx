import { useEffect } from "react";
import { X } from "lucide-react";
import { Button } from "../Button";
import { Card } from "../Card";

export interface ConfirmModalProps {
  isOpen: boolean;
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  confirmVariant?: "primary" | "secondary" | "danger";
  onConfirm: () => void | Promise<void>;
  onCancel: () => void;
  isLoading?: boolean;
}

export function ConfirmModal({
  isOpen,
  title,
  message,
  confirmText = "Confirmar",
  cancelText = "Cancelar",
  confirmVariant = "primary",
  onConfirm,
  onCancel,
  isLoading = false,
}: Readonly<ConfirmModalProps>) {
  useEffect(() => {
    function handleKeyDown(e: KeyboardEvent) {
      if (e.key === "Escape" && isOpen && !isLoading) {
        onCancel();
      }
    }
    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [isOpen, isLoading, onCancel]);

  useEffect(() => {
    if (isOpen) {
      document.body.style.overflow = "hidden";
    } else {
      document.body.style.overflow = "";
    }
    return () => {
      document.body.style.overflow = "";
    };
  }, [isOpen]);

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
      <button
        type="button"
        aria-label="Fechar modal"
        tabIndex={-1}
        onClick={onCancel}
        disabled={isLoading}
        className="fixed inset-0 bg-gray-900/40 backdrop-blur-sm animate-in fade-in duration-200 w-full h-full border-0 cursor-default focus:outline-none"
      />

      <Card
        role="dialog"
        aria-modal="true"
        aria-labelledby="confirm-modal-title"
        aria-describedby="confirm-modal-message"
        className="relative z-10 w-full max-w-md shadow-xl animate-in fade-in zoom-in-95 duration-200 overflow-hidden text-left"
      >
        <Card.Header className="flex items-center justify-between py-4 px-6 bg-gray-50/50">
          <h3
            id="confirm-modal-title"
            className="text-lg font-semibold text-gray-900 tracking-tight"
          >
            {title}
          </h3>
          <button
            onClick={onCancel}
            disabled={isLoading}
            type="button"
            className="text-gray-400 hover:text-gray-600 transition-colors p-1 rounded-lg hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-gray-300 disabled:opacity-50 disabled:cursor-not-allowed"
            title="Fechar"
            aria-label="Fechar modal"
          >
            <X size={18} />
          </button>
        </Card.Header>

        <Card.Content className="py-6 px-6">
          <p
            id="confirm-modal-message"
            className="text-sm text-gray-600 leading-relaxed"
          >
            {message}
          </p>
        </Card.Content>

        <Card.Footer className="flex items-center justify-end gap-3 py-4 px-6 bg-gray-50/30">
          <Button
            variant="secondary"
            onClick={onCancel}
            disabled={isLoading}
            type="button"
          >
            {cancelText}
          </Button>

          <Button
            variant={confirmVariant}
            onClick={onConfirm}
            disabled={isLoading}
            type="button"
          >
            {isLoading ? "Aguarde..." : confirmText}
          </Button>
        </Card.Footer>
      </Card>
    </div>
  );
}
