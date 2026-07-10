export interface Product {
  id: string;
  name: string;
  sku: string;
  colour: string;
  category: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}

export interface ProductCommand {
  name: string;
  sku: string;
  colour: string;
  category: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  isActive: boolean;
}

export interface ProductQuery {
  colour?: string;
  category?: string;
  search?: string;
  isActive?: boolean | null;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDirection?: string;
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ChartSlice {
  label: string;
  count: number;
}

export interface DashboardSummary {
  totalProducts: number;
  activeProducts: number;
  lowStockProducts: number;
  outOfStockProducts: number;
  totalInventoryValue: number;
  distinctColours: number;
  productsByColour: ChartSlice[];
  productsByCategory: ChartSlice[];
  recentlyAddedProducts: Product[];
  lowStockProductList: Product[];
}
