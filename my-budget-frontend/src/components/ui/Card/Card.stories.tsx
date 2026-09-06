import type { Meta, StoryObj } from "@storybook/react-vite";
import { Card } from "./Card";

const meta: Meta<typeof Card> = {
  title: "UI/Card",
  component: Card,
  tags: ["autodocs"],
  decorators: [
    (Story) => (
      <div className="bg-gray-50 p-10 flex justify-center">
        <div className="w-full max-w-sm">
          <Story />
        </div>
      </div>
    ),
  ],
};

export default meta;
type Story = StoryObj<typeof Card>;

export const Default: Story = {
  args: {
    children: (
      <>
        <Card.Header>
          <h3 className="font-semibold text-lg">Título do Card</h3>
        </Card.Header>
        <Card.Content>
          <p className="text-gray-500">
            Este é o conteúdo do card. Você pode colocar formulários, textos ou
            o que precisar aqui.
          </p>
        </Card.Content>
        <Card.Footer>
          <button type="button" className="text-sm font-bold text-gray-900">
            Ação
          </button>
        </Card.Footer>
      </>
    ),
  },
};
