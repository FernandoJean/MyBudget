import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Wallet, AlertCircle } from "lucide-react";
import { Card, Button, Input } from "../components";
import { useAuth } from "../contexts/AuthContext";

export function Login() {
  const currentYear = new Date().getFullYear();
  const navigate = useNavigate();

  const { login, isLoading, error: apiError } = useAuth();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  async function handleLogin(e: React.FormEvent) {
    e.preventDefault();

    const success = await login({ email, password });

    if (success) {
      navigate("/");
    }
  }

  return (
    <div className="min-h-screen w-full flex items-center justify-center bg-gray-50 flex-col p-4 sm:p-6">
      <div className="flex items-center gap-2 mb-8">
        <div className="bg-gray-900 p-2.5 rounded-xl text-white shadow-sm">
          <Wallet size={28} />
        </div>
        <h1 className="text-2xl font-bold text-gray-900 tracking-tight">
          MyBudget
        </h1>
      </div>

      <Card className="w-full max-w-md bg-white rounded-2xl border border-gray-100 shadow-xl shadow-gray-100/80">
        <Card.Content className="p-6 sm:p-8">
          <div className="text-center mb-8">
            <h2 className="text-xl font-bold text-gray-900">
              Acesse sua conta
            </h2>
            <p className="text-gray-500 text-sm mt-1">
              Gerencie suas finanças de forma simples
            </p>
          </div>

          <form onSubmit={handleLogin} className="space-y-5">
            <Input
              label="E-mail"
              type="email"
              placeholder="exemplo@email.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />

            <div className="space-y-1.5">
              <Input
                label="Senha"
                type="password"
                placeholder="••••••••"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
              <div className="flex justify-end pt-1">
                <button
                  type="button"
                  className="text-xs text-gray-500 hover:text-gray-900 transition"
                >
                  Esqueceu a senha?
                </button>
              </div>
            </div>

            {apiError && (
              <div className="flex items-center gap-2 text-sm text-red-600 bg-red-50 border border-red-200/60 p-3 rounded-xl font-medium">
                <AlertCircle size={18} className="shrink-0" />
                <span>{apiError}</span>
              </div>
            )}

            <Button
              type="submit"
              className="w-full py-3 bg-gray-900 hover:bg-gray-800 text-white font-medium rounded-xl shadow-sm hover:shadow transition-all duration-200 active:scale-[0.98]"
              isLoading={isLoading}
            >
              Entrar
            </Button>
          </form>
        </Card.Content>

        <Card.Footer className="text-center pb-8 pt-0 border-t-0">
          <p className="text-sm text-gray-500">
            Ainda não tem conta?{" "}
            <button
              type="button"
              onClick={() => navigate("/register")}
              className="text-gray-900 font-bold hover:underline transition"
            >
              Crie uma agora
            </button>
          </p>
        </Card.Footer>
      </Card>

      <footer className="mt-8 text-gray-400 text-xs text-center font-medium">
        &copy; {currentYear} MyBudget — Controle Financeiro Inteligente
      </footer>
    </div>
  );
}
