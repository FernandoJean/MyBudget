import { memo, useState, useEffect } from "react";
import { TrendingUp, DollarSign } from "lucide-react";
import { IncomeFormProps } from "../../types";
import { Button, DatePicker, FormField, Input } from "..";
import { useCurrencyInput } from "../../hooks";
import { formatDateForInput } from "../../utils";
import toast from "react-hot-toast";

export const IncomeForm = memo(
  ({ initialData, onSubmit, isLoading = false }: Readonly<IncomeFormProps>) => {
    const [description, setDescription] = useState(
      initialData?.description ?? ""
    );
    const [date, setDate] = useState(() =>
      formatDateForInput(initialData?.transactionDate)
    );
    const amount = useCurrencyInput(initialData?.amount ?? 0);

    useEffect(() => {
      setDescription(initialData?.description ?? "");
      setDate(formatDateForInput(initialData?.transactionDate));
    }, [initialData]);

    function handleSubmit(e: React.FormEvent) {
      e.preventDefault();
      if (isLoading) return;

      if (!description.trim()) {
        toast.error("A descrição da receita é obrigatória.");
        return;
      }

      if (amount.numericValue <= 0) {
        toast.error("O valor da receita deve ser maior que zero.");
        return;
      }

      if (!date) {
        toast.error("Informe a data da receita.");
        return;
      }

      onSubmit({
        description: description.trim(),
        amount: amount.numericValue,
        transactionDate: date,
      });
    }

    return (
      <form className="space-y-5 max-w-md mx-auto" onSubmit={handleSubmit}>
        {/* Cabeçalho */}
        <div className="flex items-center gap-3 mb-6">
          <div className="p-3 bg-emerald-50 rounded-2xl">
            <TrendingUp className="text-emerald-600" size={24} />
          </div>
          <div>
            <h2 className="text-xl font-black text-gray-800">
              {initialData ? "Editar Receita" : "Nova Receita"}
            </h2>
            <p className="text-sm text-gray-400">
              {initialData
                ? "Altere os dados da sua receita"
                : "Preencha os detalhes para registrar a entrada"}
            </p>
          </div>
        </div>

        {/* Descrição */}
        <FormField label="Descrição" id="income-description">
          <Input
            id="income-description"
            type="text"
            className="h-10"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            required
            placeholder="Ex: Salário, Freelance, Rendimentos..."
            disabled={isLoading}
          />
        </FormField>

        {/* Valor e Data */}
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <FormField label="Valor" id="income-amount">
            <div className="relative w-full">
              <DollarSign
                className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400 pointer-events-none"
                size={16}
              />
              <Input
                id="income-amount"
                type="text"
                className="h-10 pl-9 text-left w-full"
                value={amount.value}
                onChange={amount.onChange}
                required
                placeholder="R$ 0,00"
                disabled={isLoading}
              />
            </div>
          </FormField>

          <FormField label="Data" id="income-date">
            <DatePicker
              id="income-date"
              value={date}
              onChange={setDate}
            />
          </FormField>
        </div>

        {/* Botão de envio */}
        <Button
          type="submit"
          variant="primary"
          className="w-full mt-2 font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Receita"}
        </Button>
      </form>
    );
  }
);

IncomeForm.displayName = "IncomeForm";