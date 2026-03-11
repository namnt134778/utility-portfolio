export interface Template {
  id: string;
  name: string;
  description?: string;
  thumbnailUrl?: string;
  industry?: string;
  config: string;
  isPremium: boolean;
  createdAt: string;
}
