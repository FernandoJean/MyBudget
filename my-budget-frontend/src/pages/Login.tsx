import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Wallet } from "lucide-react";
import { Card, Button, Input } from "../components";
import { useAuth } from "../contexts/AuthContext"; // Importa o hook

export function Login() {
  const currentYear = new Date().getFullYear();
  const navigate = useNavigate();
  
  // Consumindo estados globais de autenticação
  const { login, loading, error: apiError } = useAuth();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  async function handleLogin(e: React.FormEvent) {
    e.preventDefault();

    // Dispara a requisição real enviando para o UseCase do C#
    const success = await login({ email, password });

    if (success) {
      navigate("/"); // Redireciona para a Dashboard protegida
    }
  }

  return (
    <div className="min-h-screen w-full flex items-center justify-center bg-gray-50 flex-col p-4">
      <div className="flex items-center gap-2 mb-8">
        <div className="bg-gray-900 p-2 rounded-lg text-white">
          <Wallet size={32} />
        </div>
        <h1 className="text-2xl font-bold text-gray-900 tracking-tight">MyBudget</h1>
      </div>

      <Card className="w-full max-w-md">
        <Card.Content>
          <div className="text-center mb-8">
            <h2 className="text-xl font-semibold text-gray-900">Acesse sua conta</h2>
            <p className="text-gray-500 text-sm mt-1">Gerencie suas finanças de forma simples</p>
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
            
            <div className="space-y-1">
              <Input
                label="Senha"
                type="password"
                placeholder="••••••••"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
              <div className="flex justify-end">
                <button type="button" className="text-xs text-gray-500 hover:text-gray-900 transition">
                  Esqueceu a senha?
                </button>
              </div>
            </div>

            {/* Mostra o erro do C# caso a senha/email estejam errados */}
            {apiError && (
              <p className="text-sm text-red-500 text-center font-medium bg-red-50 p-2 rounded-md">
                {apiError}
              </p>
            )}

            <Button type="submit" className="w-full py-3" isLoading={loading}>
              Entrar
            </Button>
          </form>
        </Card.Content>

        <Card.Footer className="text-center">
          <p className="text-sm text-gray-500">
            Ainda não tem conta?{" "}
            <button onClick={() => navigate("/register")} className="text-gray-900 font-bold hover:underline">
              Crie uma agora
            </button>
          </p>
        </Card.Footer>
      </Card>

      <footer className="mt-8 text-gray-400 text-xs">
        &copy; {currentYear} MyBudget - Controle Financeiro Inteligente
      </footer>
    </div>
  );
}