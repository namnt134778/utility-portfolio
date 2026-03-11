export type BlockType =
  | "hero"
  | "about"
  | "skills"
  | "projects"
  | "experience"
  | "education"
  | "contact"
  | "custom";

export interface PortfolioBlock {
  id: string;
  portfolioId: string;
  blockType: BlockType;
  sortOrder: number;
  isVisible: boolean;
  content: string; // JSON string
  createdAt: string;
  updatedAt: string;
}

export interface HeroContent {
  headline?: string;
  subheadline?: string;
  avatarUrl?: string;
  ctaText?: string;
  ctaLink?: string;
  background?: string;
}

export interface SkillItem {
  name: string;
  level?: number;
  category?: string;
}

export interface SkillsContent {
  items: SkillItem[];
}

export interface ProjectItem {
  title: string;
  description?: string;
  imageUrl?: string;
  tags?: string[];
  liveUrl?: string;
  githubUrl?: string;
}

export interface ProjectsContent {
  items: ProjectItem[];
}

export interface ExperienceItem {
  company: string;
  role: string;
  start: string;
  end: string;
  description?: string;
}

export interface ExperienceContent {
  items: ExperienceItem[];
}

export interface CreateBlockDto {
  blockType: BlockType;
  sortOrder: number;
  content?: string;
}

export interface UpdateBlockDto {
  sortOrder?: number;
  isVisible?: boolean;
  content?: string;
}

export interface ReorderBlocksDto {
  items: { id: string; sortOrder: number }[];
}
