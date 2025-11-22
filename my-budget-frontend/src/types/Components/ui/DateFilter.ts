export type DateFilterProps = {
  onChange: (startDate: string, endDate: string) => void;
};

export type GetExpensesByCategoryParams = {
  startDate?: string;
  endDate?: string;
}