import { memo, useMemo, useState } from "react";
import { Receipt, DollarSign } from "lucide-react";
import { PaymentStatus } from "../../enums";
import { ExpenseFormProps } from "../../types";
import { Button, DatePicker, FormField, Input, Select, Textarea } from "..";
import { useCurrencyInput } from "../../hooks";
import { formatDateForInput, getTodayISO } from "../../utils/";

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
    const [subcategoryId, setSubcategoryId] = useState(
      initialData?.subcategoryId ?? "",
    );
    const [observation, setObservation] = useState(
      initialData?.observation ?? "",
    );
    const [dueDate, setDueDate] = useState(() =>
      formatDateForInput(initialData?.dueDate),
    );

    const amount = useCurrencyInput(initialData?.amount ?? 0);

    const subcategoryOptions = useMemo(() => {
      return subcategories.map((s) => ({ value: s.id, label: s.name }));
    }, [subcategories]);

    const todayString = useMemo(() => getTodayISO(), []);

    function handleSubmit(event: React.FormEvent) {
      event.preventDefault();
      onSubmit({
        transactionDate,
        amount: amount.numericValue,
        description,
        paymentStatus,
        subcategoryId,
        observation: observation.trim() || null,
        dueDate: dueDate || null,
      });
    }

    return (
      <form className="space-y-6 max-w-2xl mx-auto" onSubmit={handleSubmit}>
        <div className="flex items-center gap-3 mb-6">
          <div className="p-3 bg-purple-50 rounded-2xl">
            <Receipt className="text-purple-600" size={24} />
          </div>
          <div>
            <h2 className="text-xl font-black text-gray-800">
              {initialData ? "Editar Despesa" : "Nova Despesa"}
            </h2>
            <p className="text-sm text-gray-400">
              Preencha os dados do lançamento
            </p>
          </div>
        </div>

        <div className="grid grid-cols-12 gap-5">
          <FormField
            label="Descrição"
            id="expense-description"
            className="col-span-12"
          >
            <Input
              id="expense-description"
              className="h-10"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              required
              placeholder="Ex: Conta de luz, Supermercado..."
            />
          </FormField>

          <FormField label="Valor" id="expense-amount" className="col-span-6">
            <div className="relative w-full">
              <DollarSign
                className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400 pointer-events-none"
                size={16}
              />
              <Input
                id="expense-amount"
                className="h-10 pl-9 text-left w-full"
                value={amount.value}
                onChange={amount.onChange}
                required
              />
            </div>
          </FormField>

          <Select
            label="Subcategoria"
            placeholder="Selecione..."
            value={subcategoryId}
            onValueChange={setSubcategoryId}
            options={subcategoryOptions}
            className="col-span-6 h-10"
          />

          <FormField
            label="Data da Transação"
            id="expense-date"
            className="col-span-6"
          >
            <DatePicker
              id="expense-date"
              value={transactionDate}
              onChange={setTransactionDate}
            />
          </FormField>

          <FormField
            label="Data de Vencimento"
            id="expense-due-date"
            className="col-span-6"
          >
            <DatePicker
              id="expense-due-date"
              value={dueDate}
              min={todayString}
              onChange={setDueDate}
            />
          </FormField>

          <FormField
            label="Status do Pagamento"
            id="expense-status"
            className="col-span-12"
          >
            <div className="grid grid-cols-2 gap-4">
              <label
                className={`relative flex items-center py-2.5 px-4 border rounded-lg cursor-pointer transition-all ${
                  paymentStatus === PaymentStatus.Unpaid
                    ? "border-danger bg-danger/5"
                    : "border-gray-200 hover:border-gray-300"
                }`}
              >
                <input
                  type="radio"
                  name="status"
                  className="sr-only"
                  checked={paymentStatus === PaymentStatus.Unpaid}
                  onChange={() => setPaymentStatus(PaymentStatus.Unpaid)}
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
                }`}
              >
                <input
                  type="radio"
                  name="status"
                  className="sr-only"
                  checked={paymentStatus === PaymentStatus.Paid}
                  onChange={() => setPaymentStatus(PaymentStatus.Paid)}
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

          <FormField
            label="Observações"
            id="expense-observation"
            className="col-span-12"
          >
            <Textarea
              id="expense-observation"
              value={observation}
              onChange={(e) => setObservation(e.target.value)}
              placeholder="Detalhes adicionais..."
            />
          </FormField>
        </div>

        <Button
          type="submit"
          variant="primary"
          disabled={isLoading}
          className="w-full mt-2 font-medium"
        >
          {isLoading ? "Salvando..." : "Salvar Despesa"}
        </Button>
      </form>
    );
  },
);

ExpenseForm.displayName = "ExpenseForm";