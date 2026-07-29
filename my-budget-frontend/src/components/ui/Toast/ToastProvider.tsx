import { Toaster } from "react-hot-toast";

export function ToastProvider() {
  return (
    <Toaster
      position="top-right"
      reverseOrder={false}
      toastOptions={{
        duration: 4000,
        style: {
          borderRadius: "12px",
          background: "#333",
          color: "#fff",
          padding: "16px",
          fontWeight: 500,
        },
        success: {
          style: { background: "#f0fdf4", color: "#166534" },
          iconTheme: { primary: "#22c55e", secondary: "#fff" },
        },
        error: {
          style: { background: "#fef2f2", color: "#991b1b" },
          iconTheme: { primary: "#ef4444", secondary: "#fff" },
        },
      }}
    />
  );
}
