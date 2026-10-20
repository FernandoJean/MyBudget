import { memo, useMemo, useState, useEffect } from "react";
import toast from "react-hot-toast";
import { AmountType } from "../../enums";
import {
  Subcategory,
  CreateRecurringExpenseDto,
  RecurringExpense,
} from "../../types";
import { Button, FormField, Input, Select, Textarea } from "..";
import { useCurrencyInput } from "../../hooks";

interface RecurringExpenseFormProps {
  initialData?: RecurringExpense | null;
  onSubmit: (data: CreateRecurringExpenseDto & { isActive?: boolean }) => void;
  subcategories: Subcategory[];
  isLoading?: boolean;
}

function parseAmountType(val: unknown): AmountType {
  if (val === undefined || val === null) return AmountType.Fixed;
  if (typeof val === "number") return val as AmountType;

  let strVal = "";
  if (typeof val === "string" || typeof val === "boolean") {
    strVal = String(val).trim().toLowerCase();
  } else if (typeof val === "object" && val !== null) {
    const maybeObj = val as { value?: unknown; id?: unknown };
    const innerVal = maybeObj.value ?? maybeObj.id;
    if (innerVal !== undefined && innerVal !== null) {
      return parseAmountType(innerVal);
    }
    return AmountType.Fixed;
  }

  if (!strVal) return AmountType.Fixed;

  const numVal = Number(strVal);
  if (!Number.isNaN(numVal)) {
    return numVal as AmountType;
  }

  if (strVal === "fixed") return AmountType.Fixed;
  if (strVal === "variable") return AmountType.Variable;

  return AmountType.Fixed;
}

function parseSubCategoryId(data?: RecurringExpense | null): string {
  if (!data) return "";
  const rawId =
    data.subCategoryId ??
    (data as unknown as { subcategoryId?: string }).subcategoryId ??
    "";

  if (typeof rawId === "object" && rawId !== null) {
    const idProp = (rawId as { id?: string }).id;
    return idProp ? String(idProp).toLowerCase() : "";
  }

  return String(rawId).toLowerCase();
}

export const RecurringExpenseForm = memo(
  ({
    initialData,
    onSubmit,
    subcategories,
    isLoading = false,
  }: Readonly<RecurringExpenseFormProps>) => {
    const [title, setTitle] = useState(() => initialData?.title ?? "");
    const [amountType, setAmountType] = useState<AmountType>(() =>
      parseAmountType(initialData?.amountType),
    );
    const [dueDay, setDueDay] = useState<number>(
      () => initialData?.dueDay ?? 5,
    );
    const [subCategoryId, setSubCategoryId] = useState(() =>
      parseSubCategoryId(initialData),
    );
    const [observation, setObservation] = useState(
      () => initialData?.observation ?? "",
    );
    const [isActive, setIsActive] = useState(
      () => initialData?.isActive ?? true,
    );

    const baseAmount = useCurrencyInput(initialData?.baseAmount ?? 0);
    const { setValue: setBaseAmountValue } = baseAmount;

    const subcategoryOptions = useMemo(() => {
      return subcategories.map((s) => ({
        value: String(s.id).toLowerCase(),
        label: s.name,
      }));
    }, [subcategories]);

    const amountTypeOptions = useMemo(() => {
      return [
        { value: String(AmountType.Fixed), label: "Fixo" },
        { value: String(AmountType.Variable), label: "Variável" },
      ];
    }, []);

    useEffect(() => {
      if (initialData) {
        setTitle(initialData.title ?? "");
        setAmountType(parseAmountType(initialData.amountType));
        setDueDay(initialData.dueDay ?? 5);
        setSubCategoryId(parseSubCategoryId(initialData));
        setObservation(initialData.observation ?? "");
        setIsActive(initialData.isActive ?? true);
        setBaseAmountValue(initialData.baseAmount ?? 0);
      }
    }, [initialData, setBaseAmountValue]);

    const submitButtonLabel = useMemo(() => {
      if (isLoading) return "Salvando...";
      if (initialData) return "Atualizar Conta Fixa";
      return "Salvar Conta Fixa";
    }, [isLoading, initialData]);

    function handleSubmit(event: React.FormEvent) {
      event.preventDefault();
      if (isLoading) return;

      if (!title.trim()) {
        toast.error("O título é obrigatório.");
        return;
      }

      if (baseAmount.numericValue <= 0) {
        toast.error("O valor base deve ser maior que zero.");
        return;
      }

      if (!subCategoryId) {
        toast.error("Selecione uma subcategoria.");
        return;
      }

      if (dueDay < 1 || dueDay > 31) {
        toast.error("O dia de vencimento deve ser entre 1 e 31.");
        return;
      }

      onSubmit({
        title: title.trim(),
        amountType,
        baseAmount: baseAmount.numericValue,
        dueDay: Number(dueDay),
        subCategoryId,
        observation: observation.trim() || null,
        isActive,
      });
    }

    return (
      <form className="space-y-5" onSubmit={handleSubmit}>
        <FormField label="Título" id="recurring-title">
          <Input
            id="recurring-title"
            type="text"
            className="h-10"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            required
            placeholder="Ex: Aluguel, Internet, Netflix..."
            disabled={isLoading}
          />
        </FormField>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <FormField label="Valor Base" id="recurring-amount">
            <Input
              id="recurring-amount"
              type="text"
              className="h-10 text-left w-full"
              value={baseAmount.value}
              onChange={baseAmount.onChange}
              required
              placeholder="R$ 0,00"
              disabled={isLoading}
            />
          </FormField>

          <Select
            label="Tipo de Valor"
            value={String(amountType)}
            onValueChange={(val) => setAmountType(Number(val) as AmountType)}
            options={amountTypeOptions}
            className="h-10"
            disabled={isLoading}
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <FormField label="Dia do Vencimento (1-31)" id="recurring-due-day">
            <Input
              id="recurring-due-day"
              type="number"
              min={1}
              max={31}
              className="h-10"
              value={dueDay}
              onChange={(e) => setDueDay(Number(e.target.value))}
              required
              disabled={isLoading}
            />
          </FormField>

          <Select
            label="Subcategoria"
            placeholder="Selecione..."
            value={subCategoryId}
            onValueChange={setSubCategoryId}
            options={subcategoryOptions}
            className="h-10"
            disabled={isLoading}
          />
        </div>

        <FormField label="Observação Padrão" id="recurring-observation">
          <Textarea
            id="recurring-observation"
            value={observation}
            onChange={(e) => setObservation(e.target.value)}
            placeholder="Observação copiada para as despesas do mês..."
            disabled={isLoading}
          />
        </FormField>

        {initialData && (
          <div className="flex items-center gap-2 pt-1">
            <input
              type="checkbox"
              id="recurring-active"
              checked={isActive}
              onChange={(e) => setIsActive(e.target.checked)}
              className="w-4 h-4 text-indigo-600 rounded border-gray-300 focus:ring-indigo-500"
              disabled={isLoading}
            />
            <label
              htmlFor="recurring-active"
              className="text-sm font-medium text-gray-700 cursor-pointer select-none"
            >
              Regra Ativa (desmarque para pausar a geração mensal)
            </label>
          </div>
        )}

        <Button
          type="submit"
          variant="primary"
          className="w-full font-medium"
          disabled={isLoading}
        >
          {submitButtonLabel}
        </Button>
      </form>
    );
  },
);

RecurringExpenseForm.displayName = "RecurringExpenseForm";
