import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Wallet } from "lucide-react";
import { Card, Button, Input } from "../components";
import { useCreateUser } from "../hooks/user/useCreateUser";

export function Register() {
  const currentYear = new Date().getFullYear();
  const navigate = useNavigate();
  const { handleCreateUser, loading, error: apiError } = useCreateUser();

  // Estados dos inputs baseados no CreateUserRequestDto
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [validationError, setValidationError] = useState<string | null>(null);

  async function handleRegister(e: React.FormEvent) {
    e.preventDefault();
    setValidationError(null);

    // Validação inicial do Compare local equivalente ao C#
    if (password !== confirmPassword) {
      setValidationError("As senhas não são iguais");
      return;
    }

    const result = await handleCreateUser({ name, email, password, confirmPassword });

    if (result) {
      // Usuário criado com sucesso! Redireciona para o login ou direto para a Home
      navigate("/login"); 
    }
  }

  return (
    <div className="min-h-screen w-full flex items-center justify-center bg-gray-50 flex-col p-4">
      {/* Logo */}
      <div className="flex items-center gap-2 mb-8">
        <div className="bg-gray-900 p-2 rounded-lg text-white">
          <Wallet size={32} />
        </div>
        <h1 className="text-2xl font-bold text-gray-900 tracking-tight">MyBudget</h1>
      </div>

      {/* Card de Cadastro */}
      <Card className="w-full max-w-md">
        <Card.Content>
          <div className="text-center mb-8">
            <h2 className="text-xl font-semibold text-gray-900">Crie sua conta</h2>
            <p className="text-gray-500 text-sm mt-1">Comece a controlar suas finanças hoje mesmo</p>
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
              error={validationError || undefined} // Mostra o erro de comparação local
              required
            />

            {/* Mostra erros retornados da API C# (ex: E-mail já cadastrado) */}
            {apiError && (
              <p className="text-sm text-red-500 text-center font-medium bg-red-50 p-2 rounded-md">
                {apiError}
              </p>
            )}

            <Button type="submit" className="w-full py-3 mt-2" isLoading={loading}>
              Cadastrar
            </Button>
          </form>
        </Card.Content>

        <Card.Footer className="text-center">
          <p className="text-sm text-gray-500">
            Já tem uma conta?{" "}
            <button 
              onClick={() => navigate("/login")} 
              className="text-gray-900 font-bold hover:underline"
            >
              Acesse aqui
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