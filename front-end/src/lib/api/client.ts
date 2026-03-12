const BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "/api/v1";

function getAccessToken(): string {
  if (typeof window === "undefined") return "";
  return localStorage.getItem("access_token") ?? "";
}

export async function apiClient<T>(
  path: string,
  options: RequestInit = {}
): Promise<{ success: boolean; data: T | null; message: string | null }> {
  const token = getAccessToken();
  const headers: HeadersInit = {
    "Content-Type": "application/json",
    ...options.headers,
  };
  if (token) {
    (headers as Record<string, string>)["Authorization"] = `Bearer ${token}`;
  }

  const res = await fetch(`${BASE_URL}${path}`, {
    ...options,
    headers,
    credentials: "include",
  });
  const json = await res.json().catch(() => ({}));
  if (!res.ok) {
    return { success: false, data: null, message: json.message ?? res.statusText };
  }
  return json as { success: boolean; data: T | null; message: string | null };
}

export async function apiGet<T>(path: string) {
  return apiClient<T>(path, { method: "GET" });
}

export async function apiPost<T>(path: string, body?: unknown) {
  return apiClient<T>(path, { method: "POST", body: body ? JSON.stringify(body) : undefined });
}

export async function apiPut<T>(path: string, body?: unknown) {
  return apiClient<T>(path, { method: "PUT", body: body ? JSON.stringify(body) : undefined });
}

export async function apiDelete<T>(path: string) {
  return apiClient<T>(path, { method: "DELETE" });
}
