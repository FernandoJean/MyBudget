import * as DialogPrimitive from "@radix-ui/react-dialog";
import { ModalProps } from "../../../types";

export function Modal({
  isOpen,
  onClose,
  title,
  description,
  icon,
  children,
}: Readonly<ModalProps>) {
  const hasHeader = title || description || icon;

  return (
    <DialogPrimitive.Root
      open={isOpen}
      onOpenChange={(open: boolean) => {
        if (!open) onClose();
      }}
    >
      <DialogPrimitive.Portal>
        <DialogPrimitive.Overlay className="fixed inset-0 z-50 bg-black/40 animate-in fade-in-0 duration-200" />

        <DialogPrimitive.Content className="fixed left-1/2 top-1/2 z-50 w-full max-w-lg -translate-x-1/2 -translate-y-1/2 rounded-2xl bg-white p-6 shadow-2xl border border-gray-100 overflow-visible animate-in zoom-in-95 duration-200 focus:outline-none">
          <DialogPrimitive.Close
            className="absolute top-4 right-4 text-gray-400 hover:text-gray-600 p-1.5 rounded-lg hover:bg-gray-100 transition-colors z-10 outline-none"
            aria-label="Fechar modal"
          >
            <svg
              className="w-5 h-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M6 18L18 6M6 6l12 12"
              />
            </svg>
          </DialogPrimitive.Close>

          {hasHeader && (
            <div className="flex items-center gap-3.5 mb-6 pr-8">
              {icon && (
                <div className="w-11 h-11 bg-gray-100 text-gray-900 rounded-xl flex items-center justify-center shrink-0">
                  {icon}
                </div>
              )}
              <div className="flex flex-col justify-center">
                {title && (
                  <DialogPrimitive.Title className="text-lg font-bold text-gray-900 tracking-tight leading-snug">
                    {title}
                  </DialogPrimitive.Title>
                )}
                {description && (
                  <DialogPrimitive.Description className="text-xs text-gray-500 mt-0.5 leading-normal">
                    {description}
                  </DialogPrimitive.Description>
                )}
              </div>
            </div>
          )}

          <div className="overflow-visible">{children}</div>
        </DialogPrimitive.Content>
      </DialogPrimitive.Portal>
    </DialogPrimitive.Root>
  );
}
