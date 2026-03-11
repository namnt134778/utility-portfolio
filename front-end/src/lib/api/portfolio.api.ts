import type { ApiResponse, Portfolio, CreatePortfolioDto, UpdatePortfolioDto } from "../types/portfolio.types";
import type { PortfolioBlock, CreateBlockDto, UpdateBlockDto, ReorderBlocksDto } from "../types/block.types";
import { apiGet, apiPost, apiPut, apiDelete } from "./client";

export async function getMyPortfolios(): Promise<ApiResponse<Portfolio[]>> {
  const res = await apiGet<Portfolio[]>("/portfolios");
  return res as ApiResponse<Portfolio[]>;
}

export async function getPortfolioById(id: string): Promise<ApiResponse<Portfolio>> {
  const res = await apiGet<Portfolio>(`/portfolios/${id}`);
  return res as ApiResponse<Portfolio>;
}

export async function getPortfolioBySlug(slug: string): Promise<ApiResponse<Portfolio>> {
  const res = await apiGet<Portfolio>(`/portfolios/slug/${encodeURIComponent(slug)}`);
  return res as ApiResponse<Portfolio>;
}

export async function createPortfolio(dto: CreatePortfolioDto): Promise<ApiResponse<Portfolio>> {
  const res = await apiPost<Portfolio>("/portfolios", dto);
  return res as ApiResponse<Portfolio>;
}

export async function updatePortfolio(id: string, dto: UpdatePortfolioDto): Promise<ApiResponse<Portfolio>> {
  const res = await apiPut<Portfolio>(`/portfolios/${id}`, dto);
  return res as ApiResponse<Portfolio>;
}

export async function deletePortfolio(id: string): Promise<ApiResponse<null>> {
  const res = await apiDelete<null>(`/portfolios/${id}`);
  return res as ApiResponse<null>;
}

export async function publishPortfolio(id: string): Promise<ApiResponse<null>> {
  const res = await apiPost<null>(`/portfolios/${id}/publish`);
  return res as ApiResponse<null>;
}

export async function duplicatePortfolio(id: string): Promise<ApiResponse<Portfolio>> {
  const res = await apiPost<Portfolio>(`/portfolios/${id}/duplicate`);
  return res as ApiResponse<Portfolio>;
}

export async function getBlocks(portfolioId: string): Promise<ApiResponse<PortfolioBlock[]>> {
  const res = await apiGet<PortfolioBlock[]>(`/portfolios/${portfolioId}/blocks`);
  return res as ApiResponse<PortfolioBlock[]>;
}

export async function addBlock(portfolioId: string, dto: CreateBlockDto): Promise<ApiResponse<PortfolioBlock>> {
  const res = await apiPost<PortfolioBlock>(`/portfolios/${portfolioId}/blocks`, dto);
  return res as ApiResponse<PortfolioBlock>;
}

export async function updateBlock(
  portfolioId: string,
  blockId: string,
  dto: UpdateBlockDto
): Promise<ApiResponse<PortfolioBlock>> {
  const res = await apiPut<PortfolioBlock>(`/portfolios/${portfolioId}/blocks/${blockId}`, dto);
  return res as ApiResponse<PortfolioBlock>;
}

export async function deleteBlock(portfolioId: string, blockId: string): Promise<ApiResponse<null>> {
  const res = await apiDelete<null>(`/portfolios/${portfolioId}/blocks/${blockId}`);
  return res as ApiResponse<null>;
}

export async function reorderBlocks(portfolioId: string, dto: ReorderBlocksDto): Promise<ApiResponse<null>> {
  const res = await apiPut<null>(`/portfolios/${portfolioId}/blocks/reorder`, dto);
  return res as ApiResponse<null>;
}
