import { ConfirmModalProps } from "../../types";

export function ConfirmModal({
  isOpen,
  title = "Confirmação",
  message,
  onConfirm,
  onCancel,
  confirmText = "Confirmar",
  cancelText = "Cancelar",
  loading = false,
}: Readonly<ConfirmModalProps>) {
  if (!isOpen) return null;

  return (
    <div
      aria-hidden="true"
      className="fixed inset-0 z-50 bg-black/40 flex items-center justify-center pointer-events-auto"
      onClick={onCancel}
    >
      <div
        aria-hidden="true"
        className="bg-white rounded-lg shadow-lg max-w-sm w-full p-5 pointer-events-auto"
        onClick={(e) => e.stopPropagation()}
      >
        {title && (
          <h2 className="text-lg font-semibold text-gray-800 mb-3">{title}</h2>
        )}
        <p className="text-gray-700 mb-5">{message}</p>

        <div className="flex justify-end gap-2">
          <button
            onClick={onCancel}
            disabled={loading}
            className="px-4 py-2 rounded border border-gray-300 text-gray-700 hover:bg-gray-100 transition disabled:opacity-50"
          >
            {cancelText}
          </button>
          <button
            onClick={onConfirm}
            disabled={loading}
            className={`px-4 py-2 rounded text-white transition ${
              loading ? "bg-gray-400" : "bg-gray-800 hover:bg-gray-700"
            } disabled:opacity-50`}
          >
            {loading ? "Excluindo..." : confirmText}
          </button>
        </div>
      </div>
    </div>
  );
}
