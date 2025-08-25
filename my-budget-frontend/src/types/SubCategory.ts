export interface Subcategory {
  id: string;
  name: string;
  categoryId: string;
  categoryName: string;
}

export interface SubcategoryInput {
  name: string;
  categoryId: string;
}

export interface UseSubcategoriesParams {
  reloadTrigger?: number;
}

export type SubcategoryTableProps = {
  subcategories: Subcategory[];
  onReload: () => void;
  onEdit: (subcategory: Subcategory) => void;
};

export type SubcategoryFormProps = Readonly<{
  initialData?: Readonly<SubcategoryInput>;
  onSubmit: (subcategory: SubcategoryInput) => void;
  categories: ReadonlyArray<{ id: string; name: string }>;
  submitLabel?: string;
}>;
