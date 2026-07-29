export interface Category {
  id: string;
  name: string;
  subCategoryCount: number;
}

export interface CategoryInput {
  name: string;
}

export type CategoryFormProps = Readonly<{
  initialData?: Readonly<CategoryInput>;
  onSubmit: (category: CategoryInput) => void;
  isLoading?: boolean;
}>;

export type CategoryTableProps = {
  categories: Category[];
  onReload: () => void;
  onEdit: (category: Category) => void;
  onView: (category: Category) => void;
};

export interface UseCategoriesParams {
  reloadTrigger?: number;
}
