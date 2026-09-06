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
    <AppLayout showSidebar={false}>
      <main className="max-w-5xl mx-auto px-4 sm:px-8 py-8 space-y-8">
        <NavigationCards />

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

        <UpcomingBillsCard expenses={upComingBills ?? []} />

        <BurndownChart />

        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <ExpensePieChartByCategory />
          <ExpensePieChartBySubcategory />
        </div>
      </main>
    </AppLayout>
  );
}
