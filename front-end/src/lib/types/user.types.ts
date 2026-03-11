export interface User {
  id: string;
  username: string;
  fullName?: string;
  avatarUrl?: string;
  industry?: string;
  createdAt: string;
}

export interface UpdateUserDto {
  username?: string;
  fullName?: string;
  avatarUrl?: string;
  industry?: string;
}
