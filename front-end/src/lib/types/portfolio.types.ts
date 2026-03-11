import type { PortfolioBlock } from "./block.types";

export type PortfolioStatus = "draft" | "published";

export interface Portfolio {
  id: string;
  userId: string;
  templateId?: string;
  title: string;
  slug: string;
  status: PortfolioStatus;
  customDomain?: string;
  themeConfig?: string;
  seoConfig?: string;
  createdAt: string;
  updatedAt: string;
  blocks?: PortfolioBlock[];
}

export interface CreatePortfolioDto {
  title: string;
  templateId?: string;
}

export interface UpdatePortfolioDto {
  title?: string;
  themeConfig?: string;
  seoConfig?: string;
  customDomain?: string;
}

export interface ApiResponse<T> {
  success: boolean;
  data: T | null;
  message: string | null;
}
