import { memo, useMemo, useState, useEffect } from "react";
import toast from "react-hot-toast";
import { PaymentMethod, PaymentStatus } from "../../enums";
import { ExpenseFormProps, ExpenseInput, Expense } from "../../types";
import { Button, DatePicker, FormField, Input, Select, Textarea } from "..";
import { useCurrencyInput, usePaymentCards } from "../../hooks";
import { formatDateForInput, getTodayISO } from "../../utils";

function parsePaymentMethod(value: unknown): PaymentMethod {
  if (typeof value === "number") {
    return value as PaymentMethod;
  }
  if (typeof value === "string") {
    switch (value) {
      case "Pix":
      case "1":
        return PaymentMethod.Pix;
      case "CreditCard":
      case "2":
        return PaymentMethod.CreditCard;
      case "DebitCard":
      case "3":
        return PaymentMethod.DebitCard;
      case "Cash":
      case "4":
        return PaymentMethod.Cash;
      case "BankTransfer":
      case "5":
        return PaymentMethod.BankTransfer;
      case "BankSlip":
      case "6":
        return PaymentMethod.BankSlip;
      case "Financing":
      case "7":
        return PaymentMethod.Financing;
      default:
        return PaymentMethod.Pix;
    }
  }
  return PaymentMethod.Pix;
}

function getInitialPaymentCardId(
  initialData?: Readonly<ExpenseInput> | Readonly<Expense>,
): string {
  if (
    initialData &&
    "paymentCardId" in initialData &&
    initialData.paymentCardId
  ) {
    return initialData.paymentCardId;
  }
  return "";
}

export const ExpenseForm = memo(
  ({
    initialData,
    onSubmit,
    subcategories,
    isLoading = false,
  }: Readonly<ExpenseFormProps>) => {
    const [transactionDate, setTransactionDate] = useState(() =>
      formatDateForInput(initialData?.transactionDate),
    );
    const [description, setDescription] = useState(
      initialData?.description ?? "",
    );
    const [paymentStatus, setPaymentStatus] = useState<PaymentStatus>(
      initialData?.paymentStatus ?? PaymentStatus.Unpaid,
    );
    const [paymentMethod, setPaymentMethod] = useState<PaymentMethod>(() =>
      parsePaymentMethod(initialData?.paymentMethod),
    );
    const [paymentCardId, setPaymentCardId] = useState<string>(() =>
      getInitialPaymentCardId(initialData),
    );
    const [subcategoryId, setSubcategoryId] = useState(
      initialData?.subcategoryId ?? "",
    );
    const [observation, setObservation] = useState(
      initialData?.observation ?? "",
    );
    const [dueDate, setDueDate] = useState(() =>
      formatDateForInput(initialData?.dueDate),
    );

    const { paymentCards } = usePaymentCards();

    const amount = useCurrencyInput(initialData?.amount ?? 0);
    const { setValue: setAmountValue } = amount;

    useEffect(() => {
      setDescription(initialData?.description ?? "");
      setTransactionDate(formatDateForInput(initialData?.transactionDate));
      setPaymentStatus(initialData?.paymentStatus ?? PaymentStatus.Unpaid);
      setPaymentMethod(parsePaymentMethod(initialData?.paymentMethod));
      setPaymentCardId(getInitialPaymentCardId(initialData));
      setSubcategoryId(initialData?.subcategoryId ?? "");
      setObservation(initialData?.observation ?? "");
      setDueDate(formatDateForInput(initialData?.dueDate));
      setAmountValue(initialData?.amount ?? 0);
    }, [initialData, setAmountValue]);

    const subcategoryOptions = useMemo(() => {
      return subcategories.map((s) => ({ value: s.id, label: s.name }));
    }, [subcategories]);

    const paymentMethodOptions = useMemo(
      () => [
        { value: PaymentMethod.Pix, label: "Pix" },
        { value: PaymentMethod.CreditCard, label: "Cartão de Crédito" },
        { value: PaymentMethod.DebitCard, label: "Cartão de Débito" },
        { value: PaymentMethod.Cash, label: "Dinheiro" },
        { value: PaymentMethod.BankTransfer, label: "Transferência Bancária" },
        { value: PaymentMethod.BankSlip, label: "Carnê" },
        { value: PaymentMethod.Financing, label: "Financiamento" },
      ],
      [],
    );

    const paymentCardOptions = useMemo(() => {
      return paymentCards
        .filter((card) => card.isActive)
        .map((card) => ({
          value: card.id,
          label: (
            <div className="flex items-center gap-2.5">
              <span
                className="w-3.5 h-3.5 rounded-full inline-block shrink-0 border border-black/10 shadow-sm"
                style={{ backgroundColor: card.color || "#8A05BE" }}
              />
              <span>{card.name}</span>
            </div>
          ),
        }));
    }, [paymentCards]);

    const isCardPayment =
      paymentMethod === PaymentMethod.CreditCard ||
      paymentMethod === PaymentMethod.DebitCard;

    function handleSubmit(event: React.FormEvent) {
      event.preventDefault();
      if (isLoading) return;

      if (!description.trim()) {
        toast.error("A descrição da despesa é obrigatória.");
        return;
      }

      if (amount.numericValue <= 0) {
        toast.error("O valor da despesa deve ser maior que zero.");
        return;
      }

      if (!subcategoryId) {
        toast.error("Selecione uma subcategoria.");
        return;
      }

      if (isCardPayment && !paymentCardId) {
        toast.error("Selecione qual cartão foi utilizado na compra.");
        return;
      }

      if (!transactionDate) {
        toast.error("Informe a data da transação.");
        return;
      }

      const payload: ExpenseInput = {
        transactionDate,
        amount: amount.numericValue,
        description: description.trim(),
        paymentStatus,
        paymentMethod,
        paymentCardId: isCardPayment ? paymentCardId : null,
        subcategoryId,
        observation: observation.trim() || null,
        dueDate: dueDate || null,
      };

      onSubmit(payload);
    }

    return (
      <form className="space-y-5" onSubmit={handleSubmit}>
        <FormField label="Descrição" id="expense-description">
          <Input
            id="expense-description"
            type="text"
            className="h-10"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            required
            placeholder="Ex: Conta de luz, Supermercado..."
            disabled={isLoading}
          />
        </FormField>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <FormField label="Valor" id="expense-amount">
            <Input
              id="expense-amount"
              type="text"
              className="h-10 text-left w-full"
              value={amount.value}
              onChange={amount.onChange}
              required
              placeholder="R$ 0,00"
              disabled={isLoading}
            />
          </FormField>

          <Select
            label="Subcategoria"
            placeholder="Selecione..."
            value={subcategoryId}
            onValueChange={setSubcategoryId}
            options={subcategoryOptions}
            className="h-10"
            disabled={isLoading}
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <Select
            label="Forma de Pagamento"
            placeholder="Selecione..."
            value={paymentMethod.toString()}
            onValueChange={(val) => {
              const newMethod = Number(val) as PaymentMethod;
              setPaymentMethod(newMethod);
              if (
                newMethod !== PaymentMethod.CreditCard &&
                newMethod !== PaymentMethod.DebitCard
              ) {
                setPaymentCardId("");
              }
            }}
            options={paymentMethodOptions.map((opt) => ({
              value: opt.value.toString(),
              label: opt.label,
            }))}
            className="h-10"
            disabled={isLoading}
            required
          />

          <FormField label="Data da Transação" id="expense-date">
            <DatePicker
              id="expense-date"
              value={transactionDate}
              onChange={setTransactionDate}
              disabled={isLoading}
            />
          </FormField>
        </div>

        {isCardPayment && (
          <div className="animate-in fade-in slide-in-from-top-2">
            <FormField label="Cartão Utilizado" id="expense-payment-card">
              <Select
                id="expense-payment-card"
                placeholder="Selecione o cartão..."
                value={paymentCardId}
                onValueChange={setPaymentCardId}
                options={paymentCardOptions}
                className="h-10"
                disabled={isLoading}
                required
              />
            </FormField>
          </div>
        )}

        <FormField label="Data de Vencimento" id="expense-due-date">
          <DatePicker
            id="expense-due-date"
            value={dueDate}
            min={getTodayISO()}
            onChange={setDueDate}
            disabled={isLoading}
          />
        </FormField>

        <FormField label="Status do Pagamento" id="expense-status">
          <div className="grid grid-cols-2 gap-4">
            <label
              className={`relative flex items-center py-2.5 px-4 border rounded-lg cursor-pointer transition-all ${
                paymentStatus === PaymentStatus.Unpaid
                  ? "border-danger bg-danger/5"
                  : "border-gray-200 hover:border-gray-300"
              } ${isLoading ? "opacity-60 cursor-not-allowed" : ""}`}
            >
              <input
                type="radio"
                name="status"
                className="sr-only"
                checked={paymentStatus === PaymentStatus.Unpaid}
                onChange={() =>
                  !isLoading && setPaymentStatus(PaymentStatus.Unpaid)
                }
                disabled={isLoading}
              />
              <div
                className={`w-4 h-4 rounded-full border mr-3 flex items-center justify-center ${
                  paymentStatus === PaymentStatus.Unpaid
                    ? "border-danger"
                    : "border-gray-300"
                }`}
              >
                {paymentStatus === PaymentStatus.Unpaid && (
                  <div className="w-2 h-2 bg-danger rounded-full" />
                )}
              </div>
              <span
                className={`text-sm font-medium ${
                  paymentStatus === PaymentStatus.Unpaid
                    ? "text-danger"
                    : "text-gray-600"
                }`}
              >
                Pendente
              </span>
            </label>

            <label
              className={`relative flex items-center py-2.5 px-4 border rounded-lg cursor-pointer transition-all ${
                paymentStatus === PaymentStatus.Paid
                  ? "border-success bg-success/5"
                  : "border-gray-200 hover:border-gray-300"
              } ${isLoading ? "opacity-60 cursor-not-allowed" : ""}`}
            >
              <input
                type="radio"
                name="status"
                className="sr-only"
                checked={paymentStatus === PaymentStatus.Paid}
                onChange={() =>
                  !isLoading && setPaymentStatus(PaymentStatus.Paid)
                }
                disabled={isLoading}
              />
              <div
                className={`w-4 h-4 rounded-full border mr-3 flex items-center justify-center ${
                  paymentStatus === PaymentStatus.Paid
                    ? "border-success"
                    : "border-gray-300"
                }`}
              >
                {paymentStatus === PaymentStatus.Paid && (
                  <div className="w-2 h-2 bg-success rounded-full" />
                )}
              </div>
              <span
                className={`text-sm font-medium ${
                  paymentStatus === PaymentStatus.Paid
                    ? "text-success"
                    : "text-gray-600"
                }`}
              >
                Pago
              </span>
            </label>
          </div>
        </FormField>

        <FormField label="Observações" id="expense-observation">
          <Textarea
            id="expense-observation"
            value={observation}
            onChange={(e) => setObservation(e.target.value)}
            placeholder="Detalhes adicionais..."
            disabled={isLoading}
          />
        </FormField>

        <Button
          type="submit"
          variant="primary"
          className="w-full font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Despesa"}
        </Button>
      </form>
    );
  },
);

ExpenseForm.displayName = "ExpenseForm";
