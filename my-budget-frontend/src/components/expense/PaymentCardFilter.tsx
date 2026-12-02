import { CreditCard } from "lucide-react";
import { PaymentCard } from "../../types";

export interface PaymentCardFilterProps {
  cards: ReadonlyArray<PaymentCard>;
  selectedCardId: string; // "" = Todas | "ALL_CARDS" = Todos os cartões | "<uuid>" = Cartão específico
  onChange: (cardId: string) => void;
}

export function PaymentCardFilter({
  cards,
  selectedCardId,
  onChange,
}: Readonly<PaymentCardFilterProps>) {
  const activeCards = cards.filter((c) => c.isActive);

  if (activeCards.length === 0) return null;

  return (
    <div className="flex items-center gap-2 flex-wrap">
      <button
        type="button"
        onClick={() => onChange("")}
        className={`px-3 py-1.5 rounded-full text-xs font-medium transition-all cursor-pointer border ${
          selectedCardId === ""
            ? "bg-gray-900 text-white border-gray-900 shadow-xs"
            : "bg-white text-gray-600 border-gray-200 hover:bg-gray-50"
        }`}
      >
        Todas
      </button>

      <button
        type="button"
        onClick={() =>
          onChange(selectedCardId === "ALL_CARDS" ? "" : "ALL_CARDS")
        }
        className={`inline-flex items-center gap-1.5 px-3 py-1.5 rounded-full text-xs font-medium transition-all cursor-pointer border ${
          selectedCardId === "ALL_CARDS"
            ? "bg-gray-900 text-white border-gray-900 shadow-xs"
            : "bg-white text-gray-600 border-gray-200 hover:bg-gray-50"
        }`}
      >
        <CreditCard size={13} />
        <span>Todos os cartões</span>
      </button>

      {activeCards.map((card) => {
        const isSelected = selectedCardId === card.id;
        const cardColor = card.color || "#8A05BE";

        return (
          <button
            key={card.id}
            type="button"
            onClick={() => onChange(isSelected ? "" : card.id)}
            style={
              isSelected
                ? {
                    backgroundColor: cardColor,
                    borderColor: cardColor,
                  }
                : undefined
            }
            className={`inline-flex items-center gap-2 px-3 py-1.5 rounded-full text-xs font-medium transition-all cursor-pointer border ${
              isSelected
                ? "text-white shadow-xs"
                : "bg-white text-gray-700 border-gray-200 hover:bg-gray-50"
            }`}
          >
            <span
              className="w-2.5 h-2.5 rounded-full shrink-0 border border-black/10"
              style={{
                backgroundColor: isSelected ? "#FFFFFF" : cardColor,
              }}
            />
            <span>{card.name}</span>
          </button>
        );
      })}
    </div>
  );
}
