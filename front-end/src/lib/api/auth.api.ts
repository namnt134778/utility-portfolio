import type { ApiResponse } from "../types/portfolio.types";
import type { User } from "../types/user.types";
import { apiPost } from "./client";

export interface LoginResponse {
  accessToken: string;
  user: User;
}

export async function login(email: string, password: string): Promise<ApiResponse<LoginResponse>> {
  const res = await apiPost<LoginResponse>("/auth/login", { email, password });
  return res as ApiResponse<LoginResponse>;
}

