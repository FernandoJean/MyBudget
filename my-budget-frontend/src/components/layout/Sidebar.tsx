import { NavLink } from "react-router-dom";
import {
  BarChart2,
  DollarSign,
  Folder,
  Home,
  Layers,
  Repeat,
  CreditCard,
  ChevronLeft,
  ChevronRight,
  CalendarClock,
} from "lucide-react";

export interface SidebarProps {
  isCollapsed?: boolean;
  onToggle?: () => void;
}

export function Sidebar({
  isCollapsed = false,
  onToggle,
}: Readonly<SidebarProps>) {
  const navItems = [
    { to: "/", label: "Início", icon: <Home size={18} /> },
    { to: "/expenses", label: "Despesas", icon: <DollarSign size={18} /> },
    { to: "/incomes", label: "Receitas", icon: <BarChart2 size={18} /> },
    {
      to: "/recurring-expenses",
      label: "Contas Fixas",
      icon: <Repeat size={18} />,
    },
    {
      to: "/installments",
      label: "Parcelamentos",
      icon: <CalendarClock size={18} />,
    },
    { to: "/payment-cards", label: "Cartões", icon: <CreditCard size={18} /> },
    { to: "/categories", label: "Categorias", icon: <Folder size={18} /> },
    {
      to: "/subcategories",
      label: "Subcategorias",
      icon: <Layers size={18} />,
    },
  ];

  return (
    <aside
      className={`bg-white border-r border-gray-100 flex flex-col h-full flex-shrink-0 transition-all duration-300 ease-in-out ${
        isCollapsed ? "w-[72px]" : "w-64"
      }`}
    >
      <nav className="flex-1 p-3">
        <ul className="space-y-1.5">
          {navItems.map(({ to, label, icon }) => (
            <li key={to}>
              <NavLink
                to={to}
                title={isCollapsed ? label : undefined}
                className={({ isActive }) =>
                  `flex items-center rounded-xl transition-all duration-200 text-sm font-medium h-11 ${
                    isCollapsed ? "justify-center px-0 w-full" : "gap-3 px-4"
                  } ${
                    isActive
                      ? "bg-gray-900 text-white shadow-sm"
                      : "text-gray-500 hover:bg-gray-50 hover:text-gray-900"
                  }`
                }
              >
                <div className="flex-shrink-0">{icon}</div>
                <span
                  className={`whitespace-nowrap transition-all duration-300 ${
                    isCollapsed
                      ? "w-0 opacity-0 pointer-events-none overflow-hidden"
                      : "w-auto opacity-100"
                  }`}
                >
                  {label}
                </span>
              </NavLink>
            </li>
          ))}
        </ul>
      </nav>

      <div className="p-3 border-t border-gray-50 flex items-center justify-center">
        <button
          type="button"
          onClick={onToggle}
          className={`w-full flex items-center h-10 rounded-xl text-gray-400 hover:bg-gray-50 hover:text-gray-900 transition-all duration-200 cursor-pointer ${
            isCollapsed
              ? "justify-center px-0"
              : "gap-3 px-4 text-xs font-medium uppercase tracking-wider"
          }`}
          title={isCollapsed ? "Expandir menu" : "Recolher menu"}
        >
          <div className="flex-shrink-0">
            {isCollapsed ? (
              <ChevronRight size={18} />
            ) : (
              <ChevronLeft size={18} />
            )}
          </div>

          {!isCollapsed && (
            <span className="whitespace-nowrap opacity-100 transition-opacity duration-300">
              Recolher menu
            </span>
          )}
        </button>
      </div>
    </aside>
  );
}
