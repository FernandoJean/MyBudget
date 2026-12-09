import { useState, useRef, useEffect } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../../contexts/AuthContext";
import { useDailyVerse } from "../../hooks";
import { LogOut, User, ChevronDown, Wallet, BookOpen } from "lucide-react";
import { getAvatarUrl } from "../../utils";

export function Header() {
  const { user, logout } = useAuth();
  const { verse } = useDailyVerse();
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);
  const dropdownRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    function handleClickOutside(event: MouseEvent) {
      if (
        dropdownRef.current &&
        !dropdownRef.current.contains(event.target as Node)
      ) {
        setIsDropdownOpen(false);
      }
    }
    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  const getUserInitials = (name?: string) => {
    if (!name) return "U";
    const parts = name.trim().split(" ");
    if (parts.length > 1) {
      const firstInitial = parts[0][0];
      const lastInitial = parts.at(-1)?.[0] ?? "";
      return `${firstInitial}${lastInitial}`.toUpperCase();
    }
    return parts[0][0].toUpperCase();
  };

  return (
    <header className="bg-white border-b border-gray-100 px-8 py-4 flex items-center justify-between gap-4 z-40 flex-shrink-0">
      <Link to="/" className="flex items-center gap-2 group shrink-0">
        <div className="bg-gray-900 p-1.5 rounded-md text-white group-hover:bg-gray-800 transition">
          <Wallet size={20} />
        </div>
        <span className="text-xl font-bold text-gray-900 tracking-tight">
          MyBudget
        </span>
      </Link>

      {verse && (
        <div
          title={`${verse.text} (${verse.reference})`}
          className="hidden lg:flex items-center gap-2.5 max-w-3xl px-4 py-1.5 rounded-2xl bg-gray-50 border border-gray-100 text-xs text-gray-600 min-w-0"
        >
          <BookOpen size={15} className="text-gray-400 shrink-0" />
          <p className="italic line-clamp-2 leading-snug">{verse.text}</p>
          <span className="font-semibold text-gray-800 shrink-0">
            {verse.reference}
          </span>
        </div>
      )}

      <div className="relative shrink-0" ref={dropdownRef}>
        <button
          type="button"
          onClick={() => setIsDropdownOpen((prev) => !prev)}
          className="flex items-center gap-3 p-1.5 rounded-xl hover:bg-gray-50 transition select-none group cursor-pointer"
        >
          {user?.avatarUrl ? (
            <img
              src={getAvatarUrl(user.id, user.avatarUrl)!}
              alt={user.name}
              className="w-9 h-9 rounded-lg object-cover border border-gray-200"
            />
          ) : (
            <div className="w-9 h-9 rounded-lg bg-gray-900 text-white flex items-center justify-center text-sm font-semibold tracking-wider">
              {getUserInitials(user?.name)}
            </div>
          )}

          <div className="text-left hidden sm:block">
            <p className="text-sm font-medium text-gray-700 group-hover:text-gray-900 transition line-clamp-1">
              {user?.name ?? "Usuário"}
            </p>
            <p className="text-xs text-gray-400">Minha conta</p>
          </div>

          <ChevronDown
            size={16}
            className={`text-gray-400 transition-transform duration-200 ${
              isDropdownOpen ? "rotate-180" : ""
            }`}
          />
        </button>

        {isDropdownOpen && (
          <div className="absolute right-0 mt-2 w-56 bg-white rounded-xl shadow-xl border border-gray-100 py-1.5 z-50 animate-in fade-in slide-in-from-top-2 duration-150">
            <div className="px-4 py-2 border-b border-gray-50 sm:hidden">
              <p className="text-sm font-medium text-gray-800">{user?.name}</p>
              <p className="text-xs text-gray-400 truncate">{user?.email}</p>
            </div>

            <Link
              to="/profile"
              onClick={() => setIsDropdownOpen(false)}
              className="w-full flex items-center gap-2 px-4 py-2.5 text-sm text-gray-600 hover:bg-gray-50 hover:text-gray-900 transition cursor-pointer"
            >
              <User size={16} />
              Meu Perfil
            </Link>

            <hr className="border-gray-100 my-1" />

            <button
              type="button"
              onClick={() => logout()}
              className="w-full flex items-center gap-2 px-4 py-2.5 text-sm text-red-600 hover:bg-red-50 transition font-medium cursor-pointer"
            >
              <LogOut size={16} />
              Sair do App
            </button>
          </div>
        )}
      </div>
    </header>
  );
}
