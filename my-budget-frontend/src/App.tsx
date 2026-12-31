import React from "react";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { ToastProvider } from "./components/ui/Toast";
import { useAuth } from "./contexts/AuthContext";
import { AuthProvider } from "./contexts/AuthProvider";
import { ProtectedRoute } from "./components";
import {
  CategoriesPage,
  ExpensesPage,
  Home,
  IncomesPage,
  SubcategoriesPage,
  RecurringExpensesPage,
  Login,
  Register,
  Profile,
  InstallmentPurchasesPage, 
} from "./pages";
import { PaymentCardsPage } from "./pages/PaymentCardsPage";

interface PublicRouteProps {
  children: React.ReactNode;
}

function PublicRoute({ children }: Readonly<PublicRouteProps>) {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-50">
        <div className="w-8 h-8 border-3 border-indigo-600 border-t-transparent rounded-full animate-spin" />
      </div>
    );
  }

  return isAuthenticated ? <Navigate to="/" replace /> : <>{children}</>;
}

function AppContent() {
  return (
    <Routes>
      {/* Rotas Públicas */}
      <Route
        path="/login"
        element={
          <PublicRoute>
            <Login />
          </PublicRoute>
        }
      />
      <Route
        path="/register"
        element={
          <PublicRoute>
            <Register />
          </PublicRoute>
        }
      />

      {/* Rotas Protegidas */}
      <Route element={<ProtectedRoute />}>
        <Route path="/" element={<Home />} />
        <Route path="/incomes" element={<IncomesPage />} />
        <Route path="/expenses" element={<ExpensesPage />} />
        <Route path="/recurring-expenses" element={<RecurringExpensesPage />} />
        <Route path="/categories" element={<CategoriesPage />} />
        <Route path="/subcategories" element={<SubcategoriesPage />} />
        <Route path="/profile" element={<Profile />} />
        <Route path="/payment-cards" element={<PaymentCardsPage />} />
        <Route path="/installments" element={<InstallmentPurchasesPage />} />
      </Route>

      {/* Redirecionamento Padrão */}
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <AppContent />
        <ToastProvider />
      </AuthProvider>
    </BrowserRouter>
  );
}

export default App;