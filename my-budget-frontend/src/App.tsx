import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { ToastProvider } from "./components/ui/Toast";
import { AuthProvider, useAuth } from "./contexts/AuthContext"; // Importamos o useAuth aqui também
import { ProtectedRoute } from "./components";
import {
  CategoriesPage,
  ExpensesPage,
  Home,
  IncomesPage,
  SubcategoriesPage,
  Login,
  Register,
} from "./pages";

// Componente auxiliar para impedir que usuários logados acessem a tela de Login/Register
function PublicRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated } = useAuth();

  // Se já estiver logado e tentar ir pro login, joga direto pra Home
  return isAuthenticated ? <Navigate to="/" replace /> : <>{children}</>;
}

function AppContent() {
  // Removido o 'isAuthenticated' e o 'loading' que não estavam sendo usados
  useAuth();

  return (
    <Routes>
      {/* Rotas Públicas - Protegidas para quem JÁ está logado */}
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

      {/* Bloqueador de Segurança - Tudo aqui dentro exige Token */}
      <Route element={<ProtectedRoute />}>
        <Route path="/" element={<Home />} />
        <Route path="/incomes" element={<IncomesPage />} />
        <Route path="/expenses" element={<ExpensesPage />} />
        <Route path="/categories" element={<CategoriesPage />} />
        <Route path="/subcategories" element={<SubcategoriesPage />} />
      </Route>

      {/* Redirecionamento Padrão */}
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

function App() {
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
