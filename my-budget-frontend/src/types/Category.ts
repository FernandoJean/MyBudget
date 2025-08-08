export interface Category {
  id: string;
  name: string;
}

export interface CategoryInput {
  name: string;
}

export type CategoryFormProps = Readonly<{
  initialData?: Readonly<CategoryInput>;
  onSubmit: (category: CategoryInput) => void;
  submitLabel?: string;
}>;

export type CategoryTableProps = {
  categories: Category[];
  onReload: () => void;
  onEdit: (category: Category) => void;
};

export interface UseCategoriesParams {
  reloadTrigger?: number;
}
