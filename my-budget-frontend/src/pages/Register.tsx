import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Wallet, AlertCircle } from "lucide-react";
import { Card, Button, Input } from "../components";
import { useCreateUser } from "../hooks/user/useCreateUser";

export function Register() {
  const currentYear = new Date().getFullYear();
  const navigate = useNavigate();
  const { createUser, isLoading, error: apiError } = useCreateUser();

  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [validationError, setValidationError] = useState<string | null>(null);

  async function handleRegister(e: React.FormEvent) {
    e.preventDefault();
    setValidationError(null);

    if (password !== confirmPassword) {
      setValidationError("As senhas não são iguais");
      return;
    }

    const result = await createUser({
      name,
      email,
      password,
      confirmPassword,
    });

    if (result) {
      navigate("/login");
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
            <h2 className="text-xl font-bold text-gray-900">Crie sua conta</h2>
            <p className="text-gray-500 text-sm mt-1">
              Comece a controlar suas finanças hoje mesmo
            </p>
          </div>

          <form onSubmit={handleRegister} className="space-y-4">
            <Input
              label="Nome Completo"
              type="text"
              placeholder="João Silva"
              value={name}
              onChange={(e) => setName(e.target.value)}
              required
            />

            <Input
              label="E-mail"
              type="email"
              placeholder="exemplo@email.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />

            <Input
              label="Senha"
              type="password"
              placeholder="No mínimo 8 caracteres"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />

            <Input
              label="Confirmar Senha"
              type="password"
              placeholder="Repita a senha"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              error={validationError || undefined}
              required
            />

            {apiError && (
              <div className="flex items-center gap-2 text-sm text-red-600 bg-red-50 border border-red-200/60 p-3 rounded-xl font-medium">
                <AlertCircle size={18} className="shrink-0" />
                <span>{apiError}</span>
              </div>
            )}

            <Button
              type="submit"
              className="w-full py-3 bg-gray-900 hover:bg-gray-800 text-white font-medium rounded-xl shadow-sm hover:shadow transition-all duration-200 active:scale-[0.98] mt-2"
              isLoading={isLoading}
            >
              Cadastrar
            </Button>
          </form>
        </Card.Content>

        <Card.Footer className="text-center pb-8 pt-0 border-t-0">
          <p className="text-sm text-gray-500">
            Já tem uma conta?{" "}
            <button
              type="button"
              onClick={() => navigate("/login")}
              className="text-gray-900 font-bold hover:underline transition"
            >
              Acesse aqui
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
