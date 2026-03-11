# Portfolio Builder — Project Architecture

> **Dành cho AI Agent:** Tài liệu này mô tả toàn bộ kiến trúc dự án. Hãy đọc kỹ trước khi sinh code để đảm bảo nhất quán về cấu trúc thư mục, naming convention, và luồng dữ liệu.

---

## 1. Tổng quan hệ thống

**Portfolio Builder** là nền tảng tạo portfolio online đa ngành nghề (Developer, Designer, Photographer, Writer, Marketer, v.v.), cho phép người dùng chọn template, tùy chỉnh nội dung, và publish ra subdomain/custom domain.

### Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Next.js 15 (App Router), TypeScript, Tailwind CSS, shadcn/ui |
| Backend | .NET Core 9 Web API, C# |
| Database | Supabase PostgreSQL |
| Auth | Supabase Auth (JWT) |
| Storage | Supabase Storage (images/media) |
| Realtime | Supabase Realtime (preview sync) |
| Deploy (FE) | Vercel |
| Deploy (BE) | Railway / Azure App Service |

---

## 2. Cấu trúc thư mục

```
portfolio-builder/
├── front-end/                          # Next.js App
│   ├── app/
│   │   ├── (auth)/
│   │   │   ├── login/page.tsx
│   │   │   ├── register/page.tsx
│   │   │   └── layout.tsx
│   │   ├── (dashboard)/
│   │   │   ├── dashboard/page.tsx      # Danh sách portfolio của user
│   │   │   ├── editor/[portfolioId]/   # Portfolio editor
│   │   │   │   ├── page.tsx
│   │   │   │   └── layout.tsx
│   │   │   └── layout.tsx              # Dashboard layout (sidebar, header)
│   │   ├── (public)/
│   │   │   ├── templates/page.tsx      # Thư viện template
│   │   │   └── [username]/page.tsx     # Public portfolio view
│   │   ├── api/                        # Next.js Route Handlers (proxy/webhook only)
│   │   │   └── webhooks/
│   │   ├── layout.tsx
│   │   └── globals.css
│   ├── components/
│   │   ├── ui/                         # shadcn/ui components (auto-generated)
│   │   ├── editor/
│   │   │   ├── EditorCanvas.tsx        # Main drag-drop canvas
│   │   │   ├── EditorSidebar.tsx       # Section/block controls
│   │   │   ├── EditorToolbar.tsx       # Publish, preview, undo/redo
│   │   │   ├── BlockRenderer.tsx       # Render từng block type
│   │   │   └── blocks/
│   │   │       ├── HeroBlock.tsx
│   │   │       ├── AboutBlock.tsx
│   │   │       ├── SkillsBlock.tsx
│   │   │       ├── ProjectsBlock.tsx
│   │   │       ├── ExperienceBlock.tsx
│   │   │       ├── EducationBlock.tsx
│   │   │       ├── ContactBlock.tsx
│   │   │       └── CustomBlock.tsx
│   │   ├── portfolio/
│   │   │   ├── PortfolioCard.tsx
│   │   │   └── PortfolioPreview.tsx
│   │   └── shared/
│   │       ├── Navbar.tsx
│   │       ├── Footer.tsx
│   │       └── LoadingSpinner.tsx
│   ├── lib/
│   │   ├── api/
│   │   │   ├── client.ts               # Axios/fetch base client → BackEnd
│   │   │   ├── portfolio.api.ts
│   │   │   ├── template.api.ts
│   │   │   ├── user.api.ts
│   │   │   └── upload.api.ts
│   │   ├── supabase/
│   │   │   ├── client.ts               # Supabase browser client
│   │   │   └── server.ts               # Supabase server client (RSC)
│   │   ├── stores/                     # Zustand stores
│   │   │   ├── editorStore.ts          # Editor state (blocks, history)
│   │   │   └── authStore.ts
│   │   ├── hooks/
│   │   │   ├── usePortfolio.ts
│   │   │   ├── useEditor.ts
│   │   │   └── useAuth.ts
│   │   ├── types/
│   │   │   ├── portfolio.types.ts
│   │   │   ├── block.types.ts
│   │   │   ├── template.types.ts
│   │   │   └── user.types.ts
│   │   └── utils/
│   │       ├── cn.ts                   # Tailwind class merge
│   │       └── format.ts
│   ├── public/
│   ├── .env.local
│   ├── next.config.ts
│   ├── tailwind.config.ts
│   └── package.json
│
├── BackEnd/                            # .NET Core 9 Web API
│   ├── src/
│   │   ├── PortfolioBuilder.API/       # Presentation layer
│   │   │   ├── Controllers/
│   │   │   │   ├── AuthController.cs
│   │   │   │   ├── PortfoliosController.cs
│   │   │   │   ├── TemplatesController.cs
│   │   │   │   ├── UploadsController.cs
│   │   │   │   └── UsersController.cs
│   │   │   ├── Middlewares/
│   │   │   │   ├── ExceptionMiddleware.cs
│   │   │   │   └── JwtMiddleware.cs
│   │   │   ├── Program.cs
│   │   │   └── appsettings.json
│   │   ├── PortfolioBuilder.Application/ # Business logic layer
│   │   │   ├── Interfaces/
│   │   │   │   ├── IPortfolioService.cs
│   │   │   │   ├── ITemplateService.cs
│   │   │   │   └── IStorageService.cs
│   │   │   ├── Services/
│   │   │   │   ├── PortfolioService.cs
│   │   │   │   ├── TemplateService.cs
│   │   │   │   └── StorageService.cs
│   │   │   ├── DTOs/
│   │   │   │   ├── Portfolio/
│   │   │   │   │   ├── CreatePortfolioDto.cs
│   │   │   │   │   ├── UpdatePortfolioDto.cs
│   │   │   │   │   └── PortfolioResponseDto.cs
│   │   │   │   ├── Template/
│   │   │   │   └── User/
│   │   │   └── Validators/             # FluentValidation
│   │   ├── PortfolioBuilder.Domain/    # Entities & domain logic
│   │   │   ├── Entities/
│   │   │   │   ├── User.cs
│   │   │   │   ├── Portfolio.cs
│   │   │   │   ├── PortfolioBlock.cs
│   │   │   │   ├── Template.cs
│   │   │   │   └── BlockContent.cs     # JSONB content per block
│   │   │   ├── Enums/
│   │   │   │   ├── BlockType.cs
│   │   │   │   ├── PortfolioStatus.cs
│   │   │   │   └── IndustryType.cs
│   │   │   └── Common/
│   │   │       └── BaseEntity.cs       # Id, CreatedAt, UpdatedAt
│   │   └── PortfolioBuilder.Infrastructure/ # Data access layer
│   │       ├── Persistence/
│   │       │   ├── AppDbContext.cs
│   │       │   ├── Configurations/     # EF Core Fluent API
│   │       │   └── Repositories/
│   │       │       ├── PortfolioRepository.cs
│   │       │       └── TemplateRepository.cs
│   │       ├── Supabase/
│   │       │   └── SupabaseStorageService.cs
│   │       └── DependencyInjection.cs
│   ├── tests/
│   │   ├── PortfolioBuilder.UnitTests/
│   │   └── PortfolioBuilder.IntegrationTests/
│   └── PortfolioBuilder.sln
│
└── README.md
```

---

## 3. Database Schema (Supabase PostgreSQL)

```sql
-- Users (extends Supabase auth.users)
CREATE TABLE public.profiles (
    id          UUID PRIMARY KEY REFERENCES auth.users(id) ON DELETE CASCADE,
    username    VARCHAR(50) UNIQUE NOT NULL,
    full_name   VARCHAR(100),
    avatar_url  TEXT,
    industry    VARCHAR(50),           -- 'developer', 'designer', 'photographer', etc.
    created_at  TIMESTAMPTZ DEFAULT NOW(),
    updated_at  TIMESTAMPTZ DEFAULT NOW()
);

-- Templates
CREATE TABLE public.templates (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name         VARCHAR(100) NOT NULL,
    description  TEXT,
    thumbnail_url TEXT,
    industry     VARCHAR(50),          -- null = universal
    config       JSONB NOT NULL,       -- default block layout config
    is_premium   BOOLEAN DEFAULT FALSE,
    created_at   TIMESTAMPTZ DEFAULT NOW()
);

-- Portfolios
CREATE TABLE public.portfolios (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id      UUID NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    template_id  UUID REFERENCES public.templates(id),
    title        VARCHAR(150) NOT NULL,
    slug         VARCHAR(100) UNIQUE NOT NULL,   -- portfolio-builder.app/u/[slug]
    status       VARCHAR(20) DEFAULT 'draft',    -- 'draft' | 'published'
    custom_domain VARCHAR(255),
    theme_config JSONB,               -- colors, fonts, spacing overrides
    seo_config   JSONB,               -- title, description, og_image
    created_at   TIMESTAMPTZ DEFAULT NOW(),
    updated_at   TIMESTAMPTZ DEFAULT NOW()
);

-- Portfolio Blocks (sections trong portfolio)
CREATE TABLE public.portfolio_blocks (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    portfolio_id UUID NOT NULL REFERENCES public.portfolios(id) ON DELETE CASCADE,
    block_type   VARCHAR(50) NOT NULL,  -- 'hero','about','skills','projects','experience','contact'
    sort_order   INTEGER NOT NULL,
    is_visible   BOOLEAN DEFAULT TRUE,
    content      JSONB NOT NULL,        -- flexible content per block type
    created_at   TIMESTAMPTZ DEFAULT NOW(),
    updated_at   TIMESTAMPTZ DEFAULT NOW()
);

-- Media uploads
CREATE TABLE public.media (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id      UUID NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    portfolio_id UUID REFERENCES public.portfolios(id),
    file_name    VARCHAR(255) NOT NULL,
    storage_path TEXT NOT NULL,        -- Supabase Storage path
    mime_type    VARCHAR(100),
    size_bytes   BIGINT,
    created_at   TIMESTAMPTZ DEFAULT NOW()
);

-- RLS Policies
ALTER TABLE public.portfolios ENABLE ROW LEVEL SECURITY;
CREATE POLICY "Users manage own portfolios" ON public.portfolios
    USING (auth.uid() = user_id);
CREATE POLICY "Public read published portfolios" ON public.portfolios
    FOR SELECT USING (status = 'published');
```

### JSONB Content Schema per Block Type

```json
// hero block
{ "headline": "John Doe", "subheadline": "Full Stack Developer", "avatar_url": "...", "cta_text": "View Work", "cta_link": "#projects", "background": "gradient" }

// skills block
{ "items": [{ "name": "React", "level": 90, "category": "Frontend" }] }

// projects block
{ "items": [{ "title": "...", "description": "...", "image_url": "...", "tags": ["React"], "live_url": "...", "github_url": "..." }] }

// experience block
{ "items": [{ "company": "...", "role": "...", "start": "2022-01", "end": "2024-06", "description": "..." }] }
```

---

## 4. API Endpoints (.NET Core)

### Base URL: `https://api.portfoliobuilder.app/api/v1`

#### Auth
```
POST   /auth/verify-token          # Verify Supabase JWT, return user profile
```

#### Portfolios
```
GET    /portfolios                  # Lấy danh sách portfolio của user hiện tại
POST   /portfolios                  # Tạo portfolio mới
GET    /portfolios/{id}             # Chi tiết portfolio
PUT    /portfolios/{id}             # Cập nhật portfolio (title, theme, seo)
DELETE /portfolios/{id}             # Xóa portfolio
POST   /portfolios/{id}/publish     # Publish portfolio
POST   /portfolios/{id}/duplicate   # Nhân bản portfolio
GET    /portfolios/slug/{slug}      # Public: lấy portfolio theo slug
```

#### Blocks
```
GET    /portfolios/{id}/blocks             # Lấy tất cả blocks
POST   /portfolios/{id}/blocks             # Thêm block mới
PUT    /portfolios/{id}/blocks/{blockId}   # Cập nhật content block
DELETE /portfolios/{id}/blocks/{blockId}   # Xóa block
PUT    /portfolios/{id}/blocks/reorder     # Reorder blocks (body: [{id, sort_order}])
```

#### Templates
```
GET    /templates                   # Danh sách template (filter: industry, is_premium)
GET    /templates/{id}              # Chi tiết template
```

#### Uploads
```
POST   /uploads/image               # Upload ảnh lên Supabase Storage, trả về URL
DELETE /uploads/{mediaId}           # Xóa file
```

#### Users
```
GET    /users/me                    # Profile hiện tại
PUT    /users/me                    # Cập nhật profile
GET    /users/{username}            # Public profile
```

---

## 5. Luồng xác thực (Auth Flow)

```
Browser → Supabase Auth (login/register)
       → Nhận access_token (JWT)
       → Gửi token trong header: Authorization: Bearer <token>
       → .NET API middleware verify token với Supabase JWT secret
       → Extract userId từ JWT claims
       → Xử lý request
```

**Trong .NET:** Dùng `Microsoft.AspNetCore.Authentication.JwtBearer`, cấu hình verify với Supabase JWT secret trong `appsettings.json`.

---

## 6. Editor State Management (Frontend)

Dùng **Zustand** để quản lý state editor, tách biệt khỏi server state (React Query / SWR).

```typescript
// lib/stores/editorStore.ts
interface EditorStore {
  portfolioId: string | null
  blocks: PortfolioBlock[]
  selectedBlockId: string | null
  isDirty: boolean          // có thay đổi chưa lưu
  history: PortfolioBlock[][] // undo/redo stack

  // Actions
  setBlocks: (blocks: PortfolioBlock[]) => void
  updateBlock: (blockId: string, content: Partial<BlockContent>) => void
  addBlock: (blockType: BlockType) => void
  removeBlock: (blockId: string) => void
  reorderBlocks: (from: number, to: number) => void
  undo: () => void
  redo: () => void
  saveToServer: () => Promise<void>  // debounced auto-save
}
```

---

## 7. Naming Conventions

### Frontend (TypeScript/React)
- **Components:** PascalCase — `EditorCanvas.tsx`
- **Hooks:** camelCase với prefix `use` — `usePortfolio.ts`
- **Stores:** camelCase với suffix `Store` — `editorStore.ts`
- **API functions:** camelCase — `getPortfolioById(id)`
- **Types:** PascalCase với suffix type — `PortfolioBlock`, `CreatePortfolioDto`
- **Env vars:** `NEXT_PUBLIC_` prefix cho client-side

### Backend (C#/.NET)
- **Controllers:** PascalCase suffix `Controller` — `PortfoliosController.cs`
- **Services:** PascalCase suffix `Service` — `PortfolioService.cs`
- **DTOs:** PascalCase suffix `Dto` — `CreatePortfolioDto.cs`
- **Entities:** PascalCase, singular — `Portfolio.cs`
- **Interfaces:** prefix `I` — `IPortfolioService.cs`

---

## 8. Environment Variables

### front-end/.env.local
```env
NEXT_PUBLIC_SUPABASE_URL=https://xxx.supabase.co
NEXT_PUBLIC_SUPABASE_ANON_KEY=eyJ...
NEXT_PUBLIC_API_BASE_URL=https://api.portfoliobuilder.app/api/v1
NEXT_PUBLIC_APP_URL=https://portfoliobuilder.app
```

### BackEnd/appsettings.json
```json
{
  "Supabase": {
    "Url": "https://xxx.supabase.co",
    "ServiceRoleKey": "eyJ...",
    "JwtSecret": "your-jwt-secret"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=db.xxx.supabase.co;Database=postgres;Username=postgres;Password=..."
  },
  "AllowedOrigins": ["https://portfoliobuilder.app", "http://localhost:3000"]
}
```

---

## 9. Quy tắc quan trọng cho AI Agent

1. **Không tạo logic auth riêng** — Luôn dùng Supabase Auth. Backend chỉ verify JWT.
2. **Content block lưu dạng JSONB** — Mỗi block type có schema riêng, không tạo bảng riêng cho từng loại.
3. **Frontend không gọi trực tiếp database** — Mọi data fetching đi qua .NET API, ngoại trừ Supabase Auth và Storage upload.
4. **Auto-save trong editor** — Dùng debounce 2s sau mỗi thay đổi, gọi `PUT /portfolios/{id}/blocks/{blockId}`.
5. **RLS luôn được bật** — Mọi table đều có Row Level Security trên Supabase.
6. **API response format chuẩn:**
   ```json
   { "success": true, "data": { ... }, "message": null }
   { "success": false, "data": null, "message": "Error description" }
   ```
7. **Block reorder** — Gửi toàn bộ mảng `[{id, sort_order}]` trong một request thay vì nhiều request riêng lẻ.
8. **Slug generation** — Auto-generate từ `username + portfolio title`, đảm bảo unique, lowercase, hyphenated.
