// src/components/layout/AppLayout.tsx
import { Sidebar } from "./Sidebar";
import { Header } from "./Header";
import { AppLayoutProps } from "../../types";

export function AppLayout({
  children,
  showSidebar = true,
  showHeader = true,
}: Readonly<AppLayoutProps>) {
  return (
    <div className="flex min-h-screen flex-col">
      {showHeader && <Header />}
      <div className="flex flex-1">
        {showSidebar && <Sidebar />}
        <main className="flex-1 bg-gray-100">{children}</main>
      </div>
    </div>
  );
}
