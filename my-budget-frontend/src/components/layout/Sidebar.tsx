import { NavLink } from "react-router-dom";
import { BarChart2, DollarSign, Folder, Home, Layers } from "lucide-react";

export function Sidebar() {
  const navItems = [
    { to: "/", label: "Início", icon: <Home size={18} /> },
    { to: "/expenses", label: "Despesas", icon: <DollarSign size={18} /> },
    { to: "/incomes", label: "Receitas", icon: <BarChart2 size={18} /> },
    { to: "/categories", label: "Categorias", icon: <Folder size={18} /> },
    {
      to: "/subcategories",
      label: "Subcategorias",
      icon: <Layers size={18} />,
    },
  ];

  return (
    <aside className="w-64 bg-white shadow-lg flex flex-col h-full h-screen">
      <div className="p-6 text-2xl font-bold text-gray-800">💰 Financeiro</div>
      <nav className="flex-1 p-4">
        <ul className="space-y-2">
          {navItems.map(({ to, label, icon }) => (
            <li key={to}>
              <NavLink
                to={to}
                className={({ isActive }) =>
                  `flex items-center gap-2 px-4 py-2 rounded hover:bg-gray-100 transition ${
                    isActive ? "bg-gray-200 font-semibold" : "text-gray-700"
                  }`
                }
              >
                {icon}
                <span>{label}</span>
              </NavLink>
            </li>
          ))}
        </ul>
      </nav>
    </aside>
  );
}
