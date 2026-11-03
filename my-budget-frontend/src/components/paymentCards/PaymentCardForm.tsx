import { memo, useState, useEffect } from "react";
import toast from "react-hot-toast";
import { PaymentCardFormProps } from "../../types";
import { Button, FormField, Input, Select } from "..";

const PREDEFINED_COLORS = [
  { name: "Nubank", color: "#8A05BE" },
  { name: "Itaú", color: "#EC7000" },
  { name: "Banco Inter", color: "#FF7A00" },
  { name: "C6 Bank", color: "#242424" },
  { name: "Santander", color: "#EC0000" },
  { name: "Bradesco", color: "#CC092F" },
  { name: "Neon", color: "#001E62" },
  { name: "PicPay", color: "#11C76F" },
];

export const PaymentCardForm = memo(
  ({
    initialData,
    onSubmit,
    isLoading = false,
  }: Readonly<PaymentCardFormProps>) => {
    const [name, setName] = useState(initialData?.name ?? "");
    const [color, setColor] = useState(initialData?.color ?? "#8A05BE");
    const [isActive, setIsActive] = useState(initialData?.isActive ?? true);

    const isPresetColor = PREDEFINED_COLORS.some(
      (item) => item.color.toLowerCase() === color.toLowerCase(),
    );
    const [colorSelectionMode, setColorSelectionMode] = useState<string>(
      isPresetColor ? color : "custom",
    );

    useEffect(() => {
      const initialColor = initialData?.color ?? "#8A05BE";
      setName(initialData?.name ?? "");
      setColor(initialColor);

      const matchPreset = PREDEFINED_COLORS.some(
        (item) => item.color.toLowerCase() === initialColor.toLowerCase(),
      );
      setColorSelectionMode(matchPreset ? initialColor : "custom");
      setIsActive(initialData?.isActive ?? true);
    }, [initialData]);

    function handleColorChange(selectedValue: string) {
      setColorSelectionMode(selectedValue);

      if (selectedValue !== "custom") {
        setColor(selectedValue);
      }
    }

    function handleSubmit(event: React.FormEvent) {
      event.preventDefault();
      if (isLoading) return;

      if (!name.trim()) {
        toast.error("O nome do cartão é obrigatório.");
        return;
      }

      const hexRegex = /^#([A-Fa-f0-9]{6})$/;
      if (!hexRegex.test(color)) {
        toast.error(
          "A cor deve ser um código hexadecimal válido (ex: #8A05BE).",
        );
        return;
      }

      onSubmit({
        name: name.trim(),
        color,
        isActive,
      });
    }

    const selectOptions = [
      ...PREDEFINED_COLORS.map((item) => ({
        value: item.color,
        label: (
          <div className="flex items-center gap-2.5">
            <span
              className="w-3.5 h-3.5 rounded-full inline-block shrink-0 border border-black/10 shadow-sm"
              style={{ backgroundColor: item.color }}
            />
            <span>{item.name}</span>
          </div>
        ),
      })),
      {
        value: "custom",
        label: (
          <div className="flex items-center gap-2.5 text-indigo-600 font-medium">
            <span className="w-3.5 h-3.5 rounded-full inline-block shrink-0 border border-dashed border-indigo-400 bg-indigo-50" />
            <span>Personalizada</span>
          </div>
        ),
      },
    ];

    return (
      <form className="space-y-5" onSubmit={handleSubmit}>
        <FormField label="Nome do Cartão / Instituição" id="card-name">
          <Input
            id="card-name"
            type="text"
            className="h-10"
            value={name}
            onChange={(e) => setName(e.target.value)}
            required
            placeholder="Ex: Nubank, Itaú, C6 Bank..."
            disabled={isLoading}
          />
        </FormField>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <FormField label="Cor do Cartão" id="card-color-select">
            <Select
              options={selectOptions}
              value={colorSelectionMode}
              onValueChange={handleColorChange}
              disabled={isLoading}
              placeholder="Selecione uma cor"
            />
          </FormField>

          {initialData && (
            <FormField label="Status" id="card-status">
              <div className="flex items-center h-10">
                <label className="relative flex items-center cursor-pointer gap-3">
                  <input
                    type="checkbox"
                    checked={isActive}
                    onChange={(e) => setIsActive(e.target.checked)}
                    disabled={isLoading}
                    className="w-4 h-4 text-indigo-600 border-gray-300 rounded focus:ring-indigo-500 disabled:opacity-60"
                  />
                  <span className="text-sm font-medium text-gray-700">
                    {isActive ? "Cartão Ativo" : "Cartão Inativo"}
                  </span>
                </label>
              </div>
            </FormField>
          )}
        </div>

        {colorSelectionMode === "custom" && (
          <div className="p-3 bg-gray-50 rounded-xl border border-gray-200/80 space-y-2">
            <span className="block text-xs font-semibold text-gray-600 uppercase tracking-wider">
              Definir Cor Personalizada
            </span>
            <div className="flex items-center gap-3">
              <input
                type="color"
                value={color}
                onChange={(e) => setColor(e.target.value)}
                disabled={isLoading}
                className="w-10 h-10 rounded-lg border border-gray-300 cursor-pointer p-1 bg-white disabled:opacity-60"
              />
              <Input
                id="custom-card-color"
                type="text"
                className="h-10 uppercase"
                value={color}
                onChange={(e) => setColor(e.target.value)}
                required
                placeholder="#8A05BE"
                disabled={isLoading}
                maxLength={7}
              />
            </div>
          </div>
        )}

        <Button
          type="submit"
          variant="primary"
          className="w-full font-medium"
          disabled={isLoading}
        >
          {isLoading ? "Salvando..." : "Salvar Cartão"}
        </Button>
      </form>
    );
  },
);

PaymentCardForm.displayName = "PaymentCardForm";
