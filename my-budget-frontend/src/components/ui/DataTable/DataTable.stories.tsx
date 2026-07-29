import type { Meta, StoryObj } from "@storybook/react-vite";
import { DataTable } from "./DataTable";

interface MockData {
  id: string;
  description: string;
  value: string;
}

const meta: Meta<typeof DataTable<MockData, keyof MockData>> = {
  title: "UI/DataTable",
  component: DataTable,
  tags: ["autodocs"],
};

export default meta;
type Story = StoryObj<typeof DataTable<MockData, keyof MockData>>;

export const Default: Story = {
  args: {
    data: [
      { id: "1", description: "Gasolina Lancer", value: "R$ 250,00" },
      { id: "2", description: "Supermercado", value: "R$ 450,00" },
      { id: "3", description: "Manutenção Creta", value: "R$ 1.200,00" },
    ],
    columns: [
      { label: "Descrição", accessor: "description", sortable: true }, 
      { label: "Valor", accessor: "value" },
    ],
    sortBy: "description",
    sortDirection: "asc",
    onSort: (accessor) =>
      console.log(`Disparou ordenação para a coluna: ${String(accessor)}`),
  },
};

export const Empty: Story = {
  args: {
    data: [],
    columns: [
      { label: "Descrição", accessor: "description" },
      { label: "Valor", accessor: "value" },
    ],
    emptyMessage: "Nenhum registro encontrado.",
  },
};
