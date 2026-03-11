import type { Template } from "../types/template.types";
import type { ApiResponse } from "../types/portfolio.types";
import { apiGet } from "./client";

export async function getTemplates(industry?: string, isPremium?: boolean): Promise<ApiResponse<Template[]>> {
  const params = new URLSearchParams();
  if (industry) params.set("industry", industry);
  if (isPremium !== undefined) params.set("isPremium", String(isPremium));
  const q = params.toString() ? `?${params}` : "";
  const res = await apiGet<Template[]>(`/templates${q}`);
  return res as ApiResponse<Template[]>;
}

export async function getTemplateById(id: string): Promise<ApiResponse<Template>> {
  const res = await apiGet<Template>(`/templates/${id}`);
  return res as ApiResponse<Template>;
}
