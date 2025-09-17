import React from "react";
import { ModalProps } from "../../types";

export const Modal: React.FC<ModalProps> = ({
  isOpen,
  onClose,
  title,
  children,
}) => {
  if (!isOpen) return null;

  return (
    <div
      aria-hidden="true"
      className="fixed inset-0 bg-black/40 flex justify-center items-center z-50"
      onClick={onClose}
    >
      <div
        aria-hidden="true"
        className="bg-white rounded-lg p-6 max-w-3xl w-full relative"
        onClick={(e) => e.stopPropagation()}
      >
        <button
          onClick={onClose}
          className="absolute top-3 right-3 text-gray-600 hover:text-gray-900 text-xl font-bold"
          aria-label="Fechar"
        >
          &times;
        </button>

        {title && (
          <h3 className="text-2xl font-semibold mb-4 text-center">{title}</h3>
        )}

        <div>{children}</div>
      </div>
    </div>
  );
};
