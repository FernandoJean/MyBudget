import { useState, useCallback } from "react";
import { Sidebar } from "./Sidebar";
import { Header } from "./Header";
import { AppLayoutProps } from "../../types";

export function AppLayout({
  children,
  showSidebar = true,
  showHeader = true,
}: Readonly<AppLayoutProps>) {
  const [isSidebarCollapsed, setIsSidebarCollapsed] = useState(false);

  const toggleSidebar = useCallback(() => {
    setIsSidebarCollapsed((prev) => !prev);
  }, []);

  return (
    <div className="h-dvh bg-gray-50 flex flex-col font-sans antialiased overflow-hidden">
      {showHeader && <Header />}

      <div className="flex flex-1 overflow-hidden">
        {showSidebar && (
          <Sidebar isCollapsed={isSidebarCollapsed} onToggle={toggleSidebar} />
        )}

        <main id="main-content" className="flex-1 overflow-y-auto">
          {children}
        </main>
      </div>
    </div>
  );
}
