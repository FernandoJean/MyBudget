import { Link } from "react-router-dom";
import {
  TrendingDown,
  TrendingUp,
  Folder,
  Layers,
  Repeat,
  CreditCard,
  ChevronRight,
  LucideIcon,
} from "lucide-react";

interface NavCard {
  label: string;
  description: string;
  icon: LucideIcon;
  to: string;
  iconBg: string;
  iconColor: string;
}

const NAVIGATION_CARDS: NavCard[] = [
  {
    label: "Despesas",
    description: "Saídas e saques",
    icon: TrendingDown,
    to: "/expenses",
    iconBg: "bg-red-50 group-hover:bg-red-100",
    iconColor: "text-red-600",
  },
  {
    label: "Contas Fixas",
    description: "Regras recorrentes",
    icon: Repeat,
    to: "/recurring-expenses",
    iconBg: "bg-indigo-50 group-hover:bg-indigo-100",
    iconColor: "text-indigo-600",
  },
  {
    label: "Receitas",
    description: "Entradas e ganhos",
    icon: TrendingUp,
    to: "/incomes",
    iconBg: "bg-emerald-50 group-hover:bg-emerald-100",
    iconColor: "text-emerald-600",
  },
  {
    label: "Cartões",
    description: "Gerenciar cartões",
    icon: CreditCard,
    to: "/payment-cards",
    iconBg: "bg-amber-50 group-hover:bg-amber-100",
    iconColor: "text-amber-600",
  },
  {
    label: "Categorias",
    description: "Gestão principal",
    icon: Folder,
    to: "/categories",
    iconBg: "bg-blue-50 group-hover:bg-blue-100",
    iconColor: "text-blue-600",
  },
  {
    label: "Subcategorias",
    description: "Detalhamento fino",
    icon: Layers,
    to: "/subcategories",
    iconBg: "bg-purple-50 group-hover:bg-purple-100",
    iconColor: "text-purple-600",
  },
];

export function NavigationCards() {
  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 sm:p-8">
      <div className="text-center mb-8">
        <h2 className="text-2xl sm:text-3xl font-bold text-gray-900 tracking-tight">
          Bem-vindo ao Financeiro 💰
        </h2>
        <p className="text-sm text-gray-500 mt-1">
          Escolha uma área para gerenciar
        </p>
      </div>

      {/* 
        Grid otimizado para acomodar 6 itens perfeitamente:
        - 1 coluna no mobile
        - 2 colunas em telas pequenas (sm)
        - 3 colunas em tablets (md/lg)
        - 6 colunas em telas bem largas (xl+) para ficar em uma linha única e clean, 
          ou 3x2 dependendo do espaço.
      */}
      <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 xl:grid-cols-6 gap-4 sm:gap-5">
        {NAVIGATION_CARDS.map(
          ({ label, description, icon: Icon, to, iconBg, iconColor }) => (
            <Link
              key={label}
              to={to}
              className="group relative flex flex-col justify-between p-4 sm:p-5 rounded-xl border border-gray-100 bg-white hover:border-gray-200 hover:shadow-md hover:-translate-y-0.5 transition-all duration-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-gray-900"
            >
              <div className="flex items-center justify-between mb-3">
                <div
                  className={`p-2.5 rounded-xl ${iconBg} ${iconColor} transition-colors`}
                >
                  <Icon size={22} />
                </div>
                <ChevronRight
                  size={16}
                  className="text-gray-400 group-hover:text-gray-700 group-hover:translate-x-1 transition-all duration-200"
                />
              </div>

              <div>
                <h3 className="text-sm sm:text-base font-semibold text-gray-900">
                  {label}
                </h3>
                <p className="text-xs text-gray-500 mt-0.5 line-clamp-1">
                  {description}
                </p>
              </div>
            </Link>
          ),
        )}
      </div>
    </div>
  );
}