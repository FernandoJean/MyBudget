import { useState } from "react";
import toast from "react-hot-toast";
import { PaymentMethod, PaymentMethodLabels } from "../../enums";
import {
  CreateInstallmentPurchaseDto,
  InstallmentPurchase,
  PaymentCard,
  Subcategory,
  UpdateInstallmentPurchaseDto,
} from "../../types";
import { Button, FormField, Input, Select, Textarea } from "..";
import { useCurrencyInput } from "../../hooks";
import { formatCurrency } from "../../utils";

interface InstallmentPurchaseFormProps {
  initialData?: InstallmentPurchase | null;
  subcategories: Subcategory[];
  paymentCards: PaymentCard[];
  onCreate: (data: CreateInstallmentPurchaseDto) => void;
  onUpdate: (data: UpdateInstallmentPurchaseDto) => void;
  isLoading?: boolean;
}

const methodOptions = [
  PaymentMethod.CreditCard,
  PaymentMethod.BankSlip,
  PaymentMethod.Financing,
].map((m) => ({ value: String(m), label: PaymentMethodLabels[m] }));

// Mesma regra do backend: dia 31 vira o último dia dos meses menores
function addMonths(isoDate: string, months: number): string {
  const [year, month, day] = isoDate.split("-").map(Number);
  const lastDay = new Date(year, month - 1 + months + 1, 0).getDate();

  return new Date(
    year,
    month - 1 + months,
    Math.min(day, lastDay),
  ).toLocaleDateString("pt-BR");
}

export function InstallmentPurchaseForm({
  initialData,
  subcategories,
  paymentCards,
  onCreate,
  onUpdate,
  isLoading = false,
}: Readonly<InstallmentPurchaseFormProps>) {
  const isEditing = !!initialData;

  const [title, setTitle] = useState(initialData?.title ?? "");
  const [subCategoryId, setSubCategoryId] = useState(
    initialData?.subCategoryId ?? "",
  );
  const [observation, setObservation] = useState(
    initialData?.observation ?? "",
  );
  const [method, setMethod] = useState(PaymentMethod.CreditCard);
  const [paymentCardId, setPaymentCardId] = useState("");
  const [count, setCount] = useState(2);
  const [initial, setInitial] = useState(1);
  const [firstDueDate, setFirstDueDate] = useState("");
  const [isCustomAmount, setIsCustomAmount] = useState(false);

  const total = useCurrencyInput(0);
  const amount = useCurrencyInput(0);

  const suggested =
    count > 1
      ? Math.floor(Math.round(total.numericValue * 100) / count) / 100
      : 0;
  const installmentValue = isCustomAmount ? amount.numericValue : suggested;

  const remaining = count - initial + 1;
  const showPreview =
    !!firstDueDate && count >= 2 && initial >= 1 && initial <= count;

  function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    if (isLoading) return;

    if (!title.trim()) return toast.error("O nome é obrigatório.");
    if (!subCategoryId) return toast.error("Selecione uma subcategoria.");

    const common = {
      title: title.trim(),
      subCategoryId,
      observation: observation.trim() || null,
    };

    if (isEditing) return onUpdate(common);

    const isCard = method === PaymentMethod.CreditCard;

    if (isCard && !paymentCardId) return toast.error("Selecione o cartão.");
    if (total.numericValue <= 0) return toast.error("Informe o valor total.");
    if (count < 2) return toast.error("Informe ao menos 2 prestações.");
    if (initial < 1 || initial > count)
      return toast.error("A prestação atual é inválida.");
    if (installmentValue <= 0)
      return toast.error("O valor da prestação é inválido.");
    if (!firstDueDate) return toast.error("Informe o 1º vencimento.");

    onCreate({
      ...common,
      paymentMethod: method,
      paymentCardId: isCard ? paymentCardId : null,
      totalAmount: total.numericValue,
      installmentAmount:
        isCustomAmount && installmentValue !== suggested
          ? installmentValue
          : null,
      installmentCount: count,
      initialInstallment: initial,
      firstDueDate,
    });
  }

  let submitLabel = isEditing ? "Atualizar" : "Salvar";
  if (isLoading) submitLabel = "Salvando...";

  return (
    <form className="space-y-4" onSubmit={handleSubmit}>
      <FormField label="Nome" id="installment-title">
        <Input
          id="installment-title"
          value={title}
          maxLength={240}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="Ex: Notebook"
          disabled={isLoading}
        />
      </FormField>

      <Select
        label="Subcategoria"
        placeholder="Selecione..."
        value={subCategoryId}
        onValueChange={setSubCategoryId}
        options={subcategories.map((s) => ({ value: s.id, label: s.name }))}
        disabled={isLoading}
      />

      {!isEditing && (
        <>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <Select
              label="Forma de pagamento"
              value={String(method)}
              onValueChange={(v) => setMethod(Number(v) as PaymentMethod)}
              options={methodOptions}
              disabled={isLoading}
            />
            {method === PaymentMethod.CreditCard && (
              <Select
                label="Cartão"
                placeholder="Selecione..."
                value={paymentCardId}
                onValueChange={setPaymentCardId}
                options={paymentCards.map((c) => ({
                  value: c.id,
                  label: c.name,
                }))}
                disabled={isLoading}
              />
            )}
          </div>

          <div className="grid grid-cols-2 gap-4">
            <FormField label="Valor total" id="installment-total">
              <Input
                id="installment-total"
                value={total.value}
                onChange={total.onChange}
                disabled={isLoading}
              />
            </FormField>
            <FormField label="Nº de prestações" id="installment-count">
              <Input
                id="installment-count"
                type="number"
                min={2}
                max={600}
                value={count}
                onChange={(e) => setCount(Number(e.target.value))}
                disabled={isLoading}
              />
            </FormField>
            <FormField label="Valor da prestação" id="installment-amount">
              <Input
                id="installment-amount"
                value={
                  isCustomAmount ? amount.value : formatCurrency(suggested)
                }
                onChange={(e) => {
                  // Apagar tudo volta para o valor sugerido
                  setIsCustomAmount(/[1-9]/.test(e.target.value));
                  amount.onChange(e);
                }}
                disabled={isLoading}
              />
            </FormField>
            <FormField label="Prestação atual" id="installment-initial">
              <Input
                id="installment-initial"
                type="number"
                min={1}
                max={count}
                value={initial}
                onChange={(e) => setInitial(Number(e.target.value))}
                disabled={isLoading}
              />
            </FormField>
          </div>

          <FormField label="Vencimento da 1ª prestação" id="installment-due">
            <Input
              id="installment-due"
              type="date"
              value={firstDueDate}
              onChange={(e) => setFirstDueDate(e.target.value)}
              disabled={isLoading}
            />
          </FormField>
        </>
      )}

      <FormField label="Observação" id="installment-observation">
        <Textarea
          id="installment-observation"
          value={observation}
          maxLength={500}
          onChange={(e) => setObservation(e.target.value)}
          disabled={isLoading}
        />
      </FormField>

      {!isEditing && showPreview && (
        <p className="text-xs text-gray-500">
          Serão geradas {remaining} despesa(s), de{" "}
          {addMonths(firstDueDate, initial - 1)} a{" "}
          {addMonths(firstDueDate, count - 1)}.
          {isCustomAmount &&
            ` Total da compra: ${formatCurrency(installmentValue * count)}.`}
        </p>
      )}

      <Button
        type="submit"
        variant="primary"
        className="w-full font-medium"
        disabled={isLoading}
      >
        {submitLabel}
      </Button>
    </form>
  );
}
