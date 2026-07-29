import { AppLayout } from "../components/layout/AppLayout";
import {
  BurndownChart,
  ExpensePieChartByCategory,
  ExpensePieChartBySubcategory,
  MonthlyBalanceCard,
  MonthlyTotalsCard,
  NavigationCards,
} from "../components";
import { useGetDashboardSummary, useGetUpComingBills } from "../hooks";
import { UpcomingBillsCard } from "../components/expense/UpcomingBillsCard";

export function Home() {
  const { data } = useGetDashboardSummary();
  const { upComingBills } = useGetUpComingBills();

  return (
    // Mantemos showSidebar como false para o visual limpo de "Hub Dashboard"
    // O showHeader foi removido para ativar o menu superior por padrão
    <AppLayout showSidebar={false}>
      <section className="max-w-5xl mx-auto px-8 pt-8 pb-12">
        <NavigationCards />
      </section>

      <section className="max-w-5xl mx-auto px-8 py-6 pb-12">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <MonthlyTotalsCard
            totalExpenses={data?.totalExpenseMonth ?? 0}
            totalIncomes={data?.totalIncomeMonth ?? 0}
          />

          <MonthlyBalanceCard
            currentBalance={data?.balanceMonth ?? 0}
            previousBalance={data?.previousMonthBalance ?? 0}
          />
        </div>
      </section>

      <section className="max-w-5xl mx-auto px-8 -mt-6 pb-6 pt-6">
        <UpcomingBillsCard expenses={upComingBills ?? []} />
      </section>

      <section className="max-w-5xl mx-auto px-8 pt-6 pb-12">
        <BurndownChart />
      </section>

      <section className="max-w-5xl mx-auto px-8 pt-6 pb-12">
        <ExpensePieChartByCategory />
      </section>

      <section className="max-w-5xl mx-auto px-8 pt-6 pb-12">
        <ExpensePieChartBySubcategory />
      </section>
    </AppLayout>
  );
}