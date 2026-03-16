import type { ApiResponse } from "../types/portfolio.types";
import type { User } from "../types/user.types";
import { apiPost } from "./client";

export interface LoginResponse {
  accessToken: string;
  user: User;
}

const BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "/api/v1";

export async function login(
  email: string,
  password: string,
): Promise<ApiResponse<LoginResponse>> {
  const res = await apiPost<LoginResponse>("/auth/login", { email, password });
  return res as ApiResponse<LoginResponse>;
}

export function getGoogleLoginUrl(redirectPath?: string) {
  if (typeof window === "undefined") {
    return `${BASE_URL}/auth/google`;
  }
  const url = new URL(`${BASE_URL}/auth/google`, window.location.origin);
  if (redirectPath) {
    url.searchParams.set("redirect", redirectPath);
  }
  return url.toString();
}

