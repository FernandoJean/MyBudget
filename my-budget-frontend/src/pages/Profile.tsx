import { useState, useEffect, FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import {
  User,
  Phone,
  Calendar,
  Loader2,
  CheckCircle2,
  ArrowLeft,
  Mail,
  ShieldCheck,
} from "lucide-react";
import { useAuth } from "../contexts/AuthContext";
import { useUpdateUserProfile, useGetUserProfile } from "../hooks";
import { formatPhone, unformatPhone } from "../utils";

export function Profile() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { isLoading: isFetchingProfile } = useGetUserProfile();
  const { updateUserProfile, isLoading: isUpdating, error, clearError } = useUpdateUserProfile();

  const [name, setName] = useState("");
  const [phone, setPhone] = useState("");
  const [birthDate, setBirthDate] = useState("");
  const [gender, setGender] = useState("");
  const [successMessage, setSuccessMessage] = useState(false);

  useEffect(() => {
    if (user) {
      setName(user.name ?? "");
      setPhone(formatPhone(user.phone));
      setBirthDate(user.birthDate ? user.birthDate.split("T")[0] : "");
      setGender(user.gender ?? "");
    }
  }, [user]);

  const handlePhoneChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setPhone(formatPhone(e.target.value));
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    clearError();
    setSuccessMessage(false);

    const payload = {
      name: name.trim(),
      phone: unformatPhone(phone),
      birthDate: birthDate ? new Date(birthDate).toISOString() : null,
      gender: gender || null,
    };

    const result = await updateUserProfile(payload);

    if (result) {
      setSuccessMessage(true);
      setTimeout(() => {
        setSuccessMessage(false);
      }, 3000);
    }
  };

  const getUserInitials = (name?: string) => {
    if (!name) return "U";
    const parts = name.trim().split(" ");
    if (parts.length > 1) {
      return `${parts[0][0]}${parts.at(-1)?.[0] ?? ""}`.toUpperCase();
    }
    return parts[0][0].toUpperCase();
  };

  if (isFetchingProfile && !user) {
    return (
      <div className="min-h-screen bg-gray-50/50 flex items-center justify-center p-4">
        <div className="flex items-center gap-3 text-gray-500 font-medium">
          <Loader2 size={24} className="animate-spin text-gray-900" />
          Carregando informações do perfil...
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50/50 p-4 sm:p-8">
      <div className="max-w-3xl mx-auto space-y-6">
        {/* Botão de voltar */}
        <div className="flex items-center justify-between">
          <Link
            to="/"
            className="inline-flex items-center gap-2 text-sm font-medium text-gray-500 hover:text-gray-900 transition"
          >
            <ArrowLeft size={18} />
            Voltar para o Dashboard
          </Link>
        </div>

        {/* Card de Apresentação */}
        <div className="bg-white rounded-2xl border border-gray-100 p-6 shadow-xs flex flex-col sm:flex-row items-start sm:items-center gap-5">
          <div className="relative">
            {user?.avatarUrl ? (
              <img
                src={user.avatarUrl}
                alt={user.name}
                className="w-20 h-20 rounded-2xl object-cover border-2 border-gray-100 shadow-xs"
              />
            ) : (
              <div className="w-20 h-20 rounded-2xl bg-gray-900 text-white flex items-center justify-center text-2xl font-bold tracking-wider shadow-xs">
                {getUserInitials(user?.name)}
              </div>
            )}
          </div>

          <div className="flex-1 space-y-1">
            <h1 className="text-xl font-bold text-gray-900">{user?.name}</h1>
            <p className="text-sm text-gray-500 flex items-center gap-1.5">
              <Mail size={14} className="text-gray-400" />
              {user?.email}
            </p>
            <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium bg-emerald-50 text-emerald-700 border border-emerald-100/60 mt-1">
              <ShieldCheck size={12} /> Conta Ativa
            </span>
          </div>
        </div>

        {/* Formulário de Edição */}
        <div className="bg-white rounded-2xl border border-gray-100 p-6 sm:p-8 shadow-xs">
          <div className="mb-6 border-b border-gray-100 pb-4">
            <h2 className="text-base font-bold text-gray-900 flex items-center gap-2">
              <User size={18} className="text-gray-700" /> Informações Pessoais
            </h2>
            <p className="text-xs text-gray-500 mt-0.5">
              Mantenha seus dados cadastrais atualizados
            </p>
          </div>

          {error && (
            <div className="mb-6 p-4 rounded-xl bg-red-50 border border-red-100 text-red-600 text-sm">
              {error}
            </div>
          )}

          {successMessage && (
            <div className="mb-6 p-4 rounded-xl bg-emerald-50 border border-emerald-100 text-emerald-700 text-sm flex items-center gap-2 animate-in fade-in duration-200">
              <CheckCircle2 size={18} />
              Perfil atualizado com sucesso!
            </div>
          )}

          <form onSubmit={handleSubmit} className="space-y-5">
            <div>
              <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                Nome Completo
              </label>
              <input
                type="text"
                required
                value={name}
                onChange={(e) => setName(e.target.value)}
                className="w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition"
                placeholder="Seu nome completo"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                E-mail (Não alterável)
              </label>
              <input
                type="email"
                disabled
                value={user?.email ?? ""}
                className="w-full px-4 py-2.5 rounded-xl border border-gray-100 bg-gray-50 text-sm text-gray-500 cursor-not-allowed"
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
              <div>
                <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                  Telefone
                </label>
                <div className="relative">
                  <input
                    type="text"
                    value={phone}
                    onChange={handlePhoneChange}
                    placeholder="(00) 00000-0000"
                    className="w-full px-4 py-2.5 pl-10 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition"
                  />
                  <Phone size={16} className="absolute left-3.5 top-3 text-gray-400" />
                </div>
              </div>

              <div>
                <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                  Data de Nascimento
                </label>
                <div className="relative">
                  <input
                    type="date"
                    value={birthDate}
                    onChange={(e) => setBirthDate(e.target.value)}
                    className="w-full px-4 py-2.5 pl-10 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition"
                  />
                  <Calendar size={16} className="absolute left-3.5 top-3 text-gray-400" />
                </div>
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                Gênero
              </label>
              <select
                value={gender}
                onChange={(e) => setGender(e.target.value)}
                className="w-full px-4 py-2.5 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition bg-white"
              >
                <option value="">Selecione...</option>
                <option value="MASCULINO">Masculino</option>
                <option value="FEMININO">Feminino</option>
                <option value="OUTRO">Outro</option>
                <option value="PREFIRO_NAO_INFORMAR">Prefiro não informar</option>
              </select>
            </div>

            <div className="pt-4 border-t border-gray-100 flex items-center justify-end gap-3">
              <button
                type="button"
                onClick={() => navigate("/")}
                className="px-5 py-2.5 text-sm font-medium text-gray-600 hover:bg-gray-100 rounded-xl transition cursor-pointer"
              >
                Cancelar
              </button>
              <button
                type="submit"
                disabled={isUpdating}
                className="px-6 py-2.5 text-sm font-medium bg-gray-900 hover:bg-gray-800 text-white rounded-xl transition flex items-center gap-2 cursor-pointer disabled:opacity-50 shadow-xs"
              >
                {isUpdating && <Loader2 size={16} className="animate-spin" />}
                Salvar Alterações
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}