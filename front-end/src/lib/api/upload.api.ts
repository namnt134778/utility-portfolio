import { getAccessTokenForApi } from "../supabase/client";

const BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "/api/v1";

export interface UploadResult {
  url: string;
}

export async function uploadImage(
  file: File,
  portfolioId?: string
): Promise<{ success: boolean; data?: UploadResult; message?: string }> {
  const token = await getAccessTokenForApi();
  const form = new FormData();
  form.append("file", file);
  if (portfolioId) form.append("portfolioId", portfolioId);

  const res = await fetch(`${BASE_URL}/uploads/image${portfolioId ? `?portfolioId=${portfolioId}` : ""}`, {
    method: "POST",
    headers: token ? { Authorization: `Bearer ${token}` } : {},
    body: form,
  });
  const json = await res.json().catch(() => ({}));
  if (!res.ok) return { success: false, message: json.message ?? res.statusText };
  return { success: true, data: json.data };
}
