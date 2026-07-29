import React, { useEffect, useRef } from "react";
import { ModalProps } from "../../../types";

export function Modal({
  isOpen,
  onClose,
  title,
  children,
}: Readonly<ModalProps>) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    const dialog = dialogRef.current;
    if (!dialog) return;

    if (isOpen) {
      if (!dialog.open) {
        dialog.showModal();
      }
    } else if (dialog.open) {
      dialog.close();
    }
  }, [isOpen]);

  useEffect(() => {
    const dialog = dialogRef.current;
    if (!dialog) return;

    const handleBackdropClick = (event: MouseEvent) => {
      const rect = dialog.getBoundingClientRect();
      const isClickOutside =
        event.clientX < rect.left ||
        event.clientX > rect.right ||
        event.clientY < rect.top ||
        event.clientY > rect.bottom;

      if (isClickOutside) {
        onClose();
      }
    };

    dialog.addEventListener("click", handleBackdropClick);
    return () => {
      dialog.removeEventListener("click", handleBackdropClick);
    };
  }, [onClose]);

  const handleCancel = (
    event: React.SyntheticEvent<HTMLDialogElement, Event>,
  ) => {
    event.preventDefault();
    onClose();
  };

  if (!isOpen) return null;

  return (
    <dialog
      ref={dialogRef}
      onCancel={handleCancel}
      className="fixed inset-0 m-auto bg-white rounded-lg p-6 max-w-3xl w-full shadow-xl backdrop:bg-black/40 open:animate-in open:fade-in-0 z-50"
    >
      <button
        type="button"
        onClick={onClose}
        className="absolute top-3 right-3 text-gray-500 hover:text-gray-800 text-xl font-bold p-1 rounded-lg hover:bg-gray-100 transition-colors"
        aria-label="Fechar"
      >
        &times;
      </button>

      {title && (
        <h3 className="text-2xl font-semibold mb-4 text-center text-gray-800">
          {title}
        </h3>
      )}

      <div>{children}</div>
    </dialog>
  );
}
