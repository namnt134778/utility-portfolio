import type { User, UpdateUserDto } from "../types/user.types";
import type { ApiResponse } from "../types/portfolio.types";
import { apiGet, apiPut } from "./client";

export async function getMe(): Promise<ApiResponse<User>> {
  const res = await apiGet<User>("/users/me");
  return res as ApiResponse<User>;
}

export async function updateMe(dto: UpdateUserDto): Promise<ApiResponse<User>> {
  const res = await apiPut<User>("/users/me", dto);
  return res as ApiResponse<User>;
}

export async function getUserByUsername(username: string): Promise<ApiResponse<User>> {
  const res = await apiGet<User>(`/users/${encodeURIComponent(username)}`);
  return res as ApiResponse<User>;
}
