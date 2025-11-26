import { useState } from "react";
import { PaymentStatus } from "../../enums";
import { ExpenseFormProps } from "../../types";
import { Button, FormField, Input, Select, Textarea } from "..";
import { useCurrencyInput } from "../../hooks";

function formatDateInput(date?: string | Date) {
  if (!date) return "";
  return typeof date === "string"
    ? date.split("T")[0]
    : new Date(date).toISOString().split("T")[0];
}

export function ExpenseForm({
  initialData,
  onSubmit,
  subcategories,
}: Readonly<ExpenseFormProps>) {
  const [date, setDate] = useState(formatDateInput(initialData?.date));
  const [description, setDescription] = useState(
    initialData?.description ?? ""
  );
  const [paymentStatus, setPaymentStatus] = useState<PaymentStatus>(
    initialData?.paymentStatus ?? PaymentStatus.Unpaid
  );
  const [subcategoryId, setSubcategoryId] = useState(
    initialData?.subcategoryId ?? ""
  );
  const [observation, setObservation] = useState<string | null>(
    initialData?.observation ?? ""
  );

  const amount = useCurrencyInput(initialData?.amount ?? 0);

  function isValidForm() {
    return date && amount.numericValue > 0 && description && subcategoryId;
  }

  function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    if (!isValidForm()) {
      alert("Por favor, preencha todos os campos corretamente.");
      return;
    }

    onSubmit({
      date,
      amount: amount.numericValue,
      description,
      paymentStatus,
      subcategoryId,
      observation: observation?.trim() ?? null,
    });
  }

  return (
    <form className="space-y-4 max-w-2xl mx-auto p-4" onSubmit={handleSubmit}>
      <div className="grid grid-cols-12 gap-4">
        <FormField
          label="Descrição"
          id="expense-description"
          className="col-span-12"
        >
          <Input
            id="expense-description"
            type="text"
            maxLength={255}
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            required
          />
        </FormField>
        <FormField label="Data" id="expense-date" className="col-span-6">
          <Input
            id="expense-date"
            type="date"
            value={date}
            onChange={(e) => setDate(e.target.value)}
            required
          />
        </FormField>

        <FormField label="Valor" id="expense-amount" className="col-span-6">
          <Input
            id="expense-amount"
            type="text"
            value={amount.value}
            onChange={amount.onChange}
            required
          />
        </FormField>

        <FormField
          label="Status do Pagamento"
          id="expense-status"
          className="col-span-6"
        >
          <Select
            id="expense-status"
            value={paymentStatus}
            onChange={(e) => setPaymentStatus(e.target.value as PaymentStatus)}
            options={[
              { value: PaymentStatus.Unpaid, label: "Não pago" },
              { value: PaymentStatus.Paid, label: "Pago" },
            ]}
          />
        </FormField>
        <FormField
          label="Subcategoria"
          id="expense-subcategory"
          className="col-span-6"
        >
          <Select
            id="expense-subcategory"
            value={subcategoryId}
            onChange={(e) => setSubcategoryId(e.target.value)}
            required
          >
            <option value="">Selecione...</option>
            {subcategories.map((sub) => (
              <option key={sub.id} value={sub.id}>
                {sub.name}
              </option>
            ))}
          </Select>
        </FormField>

        <FormField
          label="Observação (opcional)"
          id="expense-observation"
          className="col-span-12"
        >
          <Textarea
            id="expense-observation"
            placeholder="Digite alguma observação se quiser..."
            value={observation ?? ""}
            onChange={(e) => setObservation(e.target.value)}
          />
        </FormField>
      </div>

      <Button type="submit" variant="primary">
        Salvar Despesa
      </Button>
    </form>
  );
}
