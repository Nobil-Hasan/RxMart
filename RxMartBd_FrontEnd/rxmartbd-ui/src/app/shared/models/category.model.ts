export interface Category {
  id: number;
  parentId?: number | null;
  name: string;
  slug: string;
  imagePath?: string | null;
  subCategories?: Category[];
}