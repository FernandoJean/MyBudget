import { formatCurrency, formatDate } from "../../utils";
import { ArrowRight, CalendarClock } from "lucide-react";
import { Link } from "react-router-dom";
import { useDueDateHelpers } from "../../hooks";
import { UpComingBills } from "../../types";
import { PaymentStatus } from "../../enums";
import { Chip } from "..";

export interface UpcomingBillsCardProps {
  expenses: UpComingBills[];
}

export function UpcomingBillsCard({
  expenses,
}: Readonly<UpcomingBillsCardProps>) {
  const { getTooltip, getColorClass } = useDueDateHelpers();

  if (!expenses || expenses.length === 0) {
    return null;
  }

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 max-w-xl mx-auto flex flex-col justify-between">
      <div>
        <div className="flex items-center justify-between mb-5">
          <div className="flex items-center gap-2.5">
            <div className="p-2 bg-purple-50 text-purple-600 rounded-xl">
              <CalendarClock size={20} />
            </div>
            <h3 className="text-base font-semibold text-gray-900">
              Próximas contas a vencer
            </h3>
          </div>
          <span className="text-xs font-medium text-gray-500 bg-gray-100 px-2.5 py-1 rounded-full">
            {expenses.length} {expenses.length === 1 ? "pendente" : "pendentes"}
          </span>
        </div>

        <ul className="space-y-2.5">
          {expenses.slice(0, 4).map((exp: UpComingBills) => {
            const badgeColor = getColorClass(exp.dueDate, PaymentStatus.Unpaid);
            const tooltip = getTooltip(exp.dueDate, PaymentStatus.Unpaid);

            return (
              <li
                key={exp.id}
                className="flex items-center justify-between p-3 rounded-xl bg-gray-50/60 hover:bg-gray-50 border border-gray-100/80 transition-colors"
              >
                <div className="flex flex-col gap-1.5 min-w-0 pr-3">
                  <span className="font-medium text-sm text-gray-900 truncate">
                    {exp.description}
                  </span>

                  {exp.dueDate && (
                    <div>
                      <Chip
                        label={formatDate(exp.dueDate)}
                        tooltip={tooltip}
                        className={badgeColor}
                      />
                    </div>
                  )}
                </div>

                <span className="font-semibold text-sm text-gray-900 whitespace-nowrap">
                  {formatCurrency(exp.amount)}
                </span>
              </li>
            );
          })}
        </ul>
      </div>

      <div className="mt-5 pt-4 border-t border-gray-100 flex justify-end">
        <Link
          to="/expenses"
          className="group inline-flex items-center gap-1.5 text-xs font-semibold text-purple-600 hover:text-purple-700 transition-colors cursor-pointer"
        >
          <span>Ver todas as contas</span>
          <ArrowRight
            size={14}
            className="transition-transform duration-200 group-hover:translate-x-0.5"
          />
        </Link>
      </div>
    </div>
  );
}
