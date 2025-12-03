import { AppLayout } from "../components/layout/AppLayout";
import {
  BurndownChart,
  ExpensePieChartByCategory,
  ExpensePieChartBySubcategory,
  MonthlyBalanceCard,
  MonthlyTotalsCard,
  NavigationCards,
} from "../components";
import { useGetDashboardSummary } from "../hooks";

export function Home() {
  const { data } = useGetDashboardSummary();

  return (
    <AppLayout showSidebar={false} showHeader={false}>
      <section className="max-w-5xl mx-auto px-8 pt-8 pb-12">
        <NavigationCards />
      </section>

      <section className="max-w-5xl mx-auto px-8 py-6">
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
