import { formatCurrency, formatDate } from "../../utils";
import { ArrowRight } from "lucide-react";
import { Link } from "react-router-dom";
import { useDueDateHelpers } from "../../hooks";
import { UpComingBills } from "../../types";
import { PaymentStatus } from "../../enums";

export function UpcomingBillsCard({ expenses }: { expenses: UpComingBills[] }) {
  const { getTooltip, getColorClass } = useDueDateHelpers();

  if (!expenses || expenses.length === 0) {
    return null;
  }

  return (
    <div className="bg-white rounded-2xl shadow-md p-6">
      <h3 className="text-xl font-semibold text-center mb-4 text-gray-900">
        Próximas contas a vencer
      </h3>

      <ul className="space-y-3">
        {expenses.slice(0, 4).map((exp: UpComingBills) => {
          const badgeColor = getColorClass(exp.dueDate, PaymentStatus.Unpaid);
          const tooltip = getTooltip(exp.dueDate, PaymentStatus.Unpaid);

          return (
            <li
              key={exp.id}
              className={`
                rounded-lg 
                px-3 py-2 
                shadow-sm 
                text-gray-800 
                flex items-center justify-between
                ${badgeColor}   // <-- AQUI A COR ESTÁ NO CARD
              `}
              title={tooltip}
            >
              {/* ESQUERDA */}
              <div className="flex flex-col">
                <span className="font-semibold text-gray-900">
                  {exp.description}
                </span>

                {/* A data agora está sem cor */}
                <span className="text-xs mt-1 px-2 py-0.5 rounded-md font-medium">
                  {formatDate(exp.dueDate ?? "")}
                </span>
              </div>

              {/* DIREITA */}
              <span className="font-semibold text-gray-900">
                {formatCurrency(exp.amount)}
              </span>
            </li>
          );
        })}
      </ul>

      <Link
        to="/expenses"
        className="flex items-center gap-1 text-blue-600 hover:underline mt-4 text-sm"
      >
        Ver todas <ArrowRight size={16} />
      </Link>
    </div>
  );
}
