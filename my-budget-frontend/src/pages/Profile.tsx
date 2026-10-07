import { useState, useEffect, FormEvent, useRef, ChangeEvent } from "react";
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
  KeyRound,
  Eye,
  EyeOff,
  Lock,
  Camera,
} from "lucide-react";
import { useAuth } from "../contexts/AuthContext";
import {
  useUpdateUserProfile,
  useGetUserProfile,
  useChangePassword,
  useUploadAvatar,
} from "../hooks";
import { formatPhone, unformatPhone, getAvatarUrl } from "../utils";

export function Profile() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const fileInputRef = useRef<HTMLInputElement>(null);

  const { fetchProfile, isLoading: isFetchingProfile } = useGetUserProfile();

  const {
    updateUserProfile,
    isLoading: isUpdating,
    error: profileError,
    clearError: clearProfileError,
  } = useUpdateUserProfile();

  const {
    changePassword,
    isLoading: isChangingPassword,
    error: passwordError,
    clearError: clearPasswordError,
  } = useChangePassword();

  const {
    uploadAvatar,
    isLoading: isUploadingAvatar,
    error: avatarError,
    clearError: clearAvatarError,
  } = useUploadAvatar();

  // Estados do perfil
  const [name, setName] = useState("");
  const [phone, setPhone] = useState("");
  const [birthDate, setBirthDate] = useState("");
  const [gender, setGender] = useState("");
  const [profileSuccessMessage, setProfileSuccessMessage] = useState(false);
  const [avatarKey, setAvatarKey] = useState<number>(Date.now());

  // Estados de alteração de palavra-passe
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmNewPassword, setConfirmNewPassword] = useState("");
  const [showCurrentPassword, setShowCurrentPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [passwordSuccessMessage, setPasswordSuccessMessage] = useState(false);
  const [clientPasswordError, setClientPasswordError] = useState<string | null>(
    null,
  );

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

  const handleAvatarClick = () => {
    fileInputRef.current?.click();
  };

  const handleFileChange = async (e: ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    clearAvatarError();
    const success = await uploadAvatar(file);

    if (success) {
      await fetchProfile();
      setAvatarKey(Date.now());
    }

    if (fileInputRef.current) {
      fileInputRef.current.value = "";
    }
  };

  const handleProfileSubmit = async (e: FormEvent) => {
    e.preventDefault();
    clearProfileError();
    setProfileSuccessMessage(false);

    const payload = {
      name: name.trim(),
      phone: unformatPhone(phone),
      birthDate: birthDate
        ? new Date(`${birthDate}T00:00:00`).toISOString()
        : null,
      gender: gender || null,
    };

    const result = await updateUserProfile(payload);

    if (result) {
      setProfileSuccessMessage(true);
      setTimeout(() => {
        setProfileSuccessMessage(false);
      }, 3000);
    }
  };

  const handlePasswordSubmit = async (e: FormEvent) => {
    e.preventDefault();
    clearPasswordError();
    setClientPasswordError(null);
    setPasswordSuccessMessage(false);

    if (newPassword !== confirmNewPassword) {
      setClientPasswordError(
        "A nova palavra-passe e a confirmação não coincidem.",
      );
      return;
    }

    if (newPassword.length < 8) {
      setClientPasswordError(
        "A nova palavra-passe deve ter no mínimo 8 carateres.",
      );
      return;
    }

    const success = await changePassword({
      currentPassword,
      newPassword,
      confirmNewPassword,
    });

    if (success) {
      setPasswordSuccessMessage(true);
      setCurrentPassword("");
      setNewPassword("");
      setConfirmNewPassword("");

      setTimeout(() => {
        setPasswordSuccessMessage(false);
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
          <Loader2 size={24} className="animate-spin text-gray-900" />A carregar
          informações do perfil...
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50/50 p-4 sm:p-8">
      <div className="max-w-3xl mx-auto space-y-6">
        <div className="flex items-center justify-between">
          <Link
            to="/"
            className="inline-flex items-center gap-2 text-sm font-medium text-gray-500 hover:text-gray-900 transition"
          >
            <ArrowLeft size={18} />
            Voltar ao Painel
          </Link>
        </div>

        <div className="bg-white rounded-2xl border border-gray-100 p-6 shadow-xs flex flex-col sm:flex-row items-start sm:items-center gap-5">
          <div className="relative group">
            <input
              type="file"
              ref={fileInputRef}
              onChange={handleFileChange}
              accept="image/jpeg,image/png,image/webp"
              className="hidden"
            />

            {user?.avatarUrl ? (
              <img
                src={`${getAvatarUrl(user.id, user.avatarUrl)}?v=${avatarKey}`}
                alt={user.name}
                className="w-20 h-20 rounded-2xl object-cover border-2 border-gray-100 shadow-xs"
              />
            ) : (
              <div className="w-20 h-20 rounded-2xl bg-gray-900 text-white flex items-center justify-center text-2xl font-bold tracking-wider shadow-xs">
                {getUserInitials(user?.name)}
              </div>
            )}

            <button
              type="button"
              onClick={handleAvatarClick}
              disabled={isUploadingAvatar}
              className="absolute inset-0 bg-black/40 rounded-2xl flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity duration-200 cursor-pointer disabled:cursor-not-allowed"
              title="Alterar foto de perfil"
            >
              {isUploadingAvatar ? (
                <Loader2 size={22} className="text-white animate-spin" />
              ) : (
                <Camera size={22} className="text-white" />
              )}
            </button>
          </div>

          <div className="flex-1 space-y-1">
            <div className="flex items-center gap-3">
              <h1 className="text-xl font-bold text-gray-900">{user?.name}</h1>
              <button
                type="button"
                onClick={handleAvatarClick}
                disabled={isUploadingAvatar}
                className="text-xs font-medium text-gray-600 hover:text-gray-900 bg-gray-100 hover:bg-gray-200 px-2.5 py-1 rounded-lg transition cursor-pointer flex items-center gap-1.5 sm:hidden"
              >
                {isUploadingAvatar ? (
                  <Loader2 size={12} className="animate-spin" />
                ) : (
                  <Camera size={12} />
                )}
                Alterar foto
              </button>
            </div>

            <p className="text-sm text-gray-500 flex items-center gap-1.5">
              <Mail size={14} className="text-gray-400" />
              {user?.email}
            </p>

            <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium bg-emerald-50 text-emerald-700 border border-emerald-100/60 mt-1">
              <ShieldCheck size={12} /> Conta Ativa
            </span>

            {avatarError && (
              <p className="text-xs text-red-600 font-medium mt-1">
                {avatarError}
              </p>
            )}
          </div>
        </div>

        <div className="bg-white rounded-2xl border border-gray-100 p-6 sm:p-8 shadow-xs">
          <div className="mb-6 border-b border-gray-100 pb-4">
            <h2 className="text-base font-bold text-gray-900 flex items-center gap-2">
              <User size={18} className="text-gray-700" /> Informações Pessoais
            </h2>
            <p className="text-xs text-gray-500 mt-0.5">
              Mantenha os seus dados cadastrais atualizados
            </p>
          </div>

          {profileError && (
            <div className="mb-6 p-4 rounded-xl bg-red-50 border border-red-100 text-red-600 text-sm">
              {profileError}
            </div>
          )}

          {profileSuccessMessage && (
            <div className="mb-6 p-4 rounded-xl bg-emerald-50 border border-emerald-100 text-emerald-700 text-sm flex items-center gap-2 animate-in fade-in duration-200">
              <CheckCircle2 size={18} />
              Perfil atualizado com sucesso!
            </div>
          )}

          <form onSubmit={handleProfileSubmit} className="space-y-5">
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
                placeholder="O seu nome completo"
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
                  <Phone
                    size={16}
                    className="absolute left-3.5 top-3 text-gray-400"
                  />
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
                  <Calendar
                    size={16}
                    className="absolute left-3.5 top-3 text-gray-400"
                  />
                </div>
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                Género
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
                <option value="PREFIRO_NAO_INFORMAR">
                  Prefiro não informar
                </option>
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
                Guardar Alterações
              </button>
            </div>
          </form>
        </div>

        <div className="bg-white rounded-2xl border border-gray-100 p-6 sm:p-8 shadow-xs">
          <div className="mb-6 border-b border-gray-100 pb-4">
            <h2 className="text-base font-bold text-gray-900 flex items-center gap-2">
              <KeyRound size={18} className="text-gray-700" /> Segurança e
              Palavra-Passe
            </h2>
            <p className="text-xs text-gray-500 mt-0.5">
              Atualize a sua palavra-passe periodicamente para manter a conta
              segura
            </p>
          </div>

          {(passwordError || clientPasswordError) && (
            <div className="mb-6 p-4 rounded-xl bg-red-50 border border-red-100 text-red-600 text-sm">
              {clientPasswordError || passwordError}
            </div>
          )}

          {passwordSuccessMessage && (
            <div className="mb-6 p-4 rounded-xl bg-emerald-50 border border-emerald-100 text-emerald-700 text-sm flex items-center gap-2 animate-in fade-in duration-200">
              <CheckCircle2 size={18} />A sua palavra-passe foi alterada com
              sucesso!
            </div>
          )}

          <form onSubmit={handlePasswordSubmit} className="space-y-5">
            <div>
              <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                Palavra-Passe Atual
              </label>
              <div className="relative">
                <input
                  type={showCurrentPassword ? "text" : "password"}
                  required
                  value={currentPassword}
                  onChange={(e) => setCurrentPassword(e.target.value)}
                  placeholder="A sua palavra-passe atual"
                  className="w-full px-4 py-2.5 pl-10 pr-10 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition"
                />
                <Lock
                  size={16}
                  className="absolute left-3.5 top-3 text-gray-400"
                />
                <button
                  type="button"
                  onClick={() => setShowCurrentPassword((prev) => !prev)}
                  className="absolute right-3.5 top-3 text-gray-400 hover:text-gray-600 cursor-pointer"
                >
                  {showCurrentPassword ? (
                    <EyeOff size={16} />
                  ) : (
                    <Eye size={16} />
                  )}
                </button>
              </div>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
              <div>
                <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                  Nova Palavra-Passe
                </label>
                <div className="relative">
                  <input
                    type={showNewPassword ? "text" : "password"}
                    required
                    minLength={8}
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
                    placeholder="Mínimo 8 carateres"
                    className="w-full px-4 py-2.5 pl-10 pr-10 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition"
                  />
                  <Lock
                    size={16}
                    className="absolute left-3.5 top-3 text-gray-400"
                  />
                  <button
                    type="button"
                    onClick={() => setShowNewPassword((prev) => !prev)}
                    className="absolute right-3.5 top-3 text-gray-400 hover:text-gray-600 cursor-pointer"
                  >
                    {showNewPassword ? <EyeOff size={16} /> : <Eye size={16} />}
                  </button>
                </div>
              </div>

              <div>
                <label className="block text-xs font-semibold text-gray-700 uppercase tracking-wider mb-1.5">
                  Confirmar Nova Palavra-Passe
                </label>
                <div className="relative">
                  <input
                    type={showConfirmPassword ? "text" : "password"}
                    required
                    value={confirmNewPassword}
                    onChange={(e) => setConfirmNewPassword(e.target.value)}
                    placeholder="Repita a nova palavra-passe"
                    className="w-full px-4 py-2.5 pl-10 pr-10 rounded-xl border border-gray-200 text-sm text-gray-900 focus:outline-hidden focus:ring-2 focus:ring-gray-900 focus:border-transparent transition"
                  />
                  <Lock
                    size={16}
                    className="absolute left-3.5 top-3 text-gray-400"
                  />
                  <button
                    type="button"
                    onClick={() => setShowConfirmPassword((prev) => !prev)}
                    className="absolute right-3.5 top-3 text-gray-400 hover:text-gray-600 cursor-pointer"
                  >
                    {showConfirmPassword ? (
                      <EyeOff size={16} />
                    ) : (
                      <Eye size={16} />
                    )}
                  </button>
                </div>
              </div>
            </div>

            <div className="pt-4 border-t border-gray-100 flex items-center justify-end">
              <button
                type="submit"
                disabled={isChangingPassword}
                className="px-6 py-2.5 text-sm font-medium bg-gray-900 hover:bg-gray-800 text-white rounded-xl transition flex items-center gap-2 cursor-pointer disabled:opacity-50 shadow-xs"
              >
                {isChangingPassword && (
                  <Loader2 size={16} className="animate-spin" />
                )}
                Alterar Palavra-Passe
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}
