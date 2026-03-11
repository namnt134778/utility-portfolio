-- Portfolio Builder - Supabase PostgreSQL schema (run in SQL Editor)
-- Users (extends Supabase auth.users)
CREATE TABLE IF NOT EXISTS public.profiles (
    id          UUID PRIMARY KEY REFERENCES auth.users(id) ON DELETE CASCADE,
    username    VARCHAR(50) UNIQUE NOT NULL,
    full_name   VARCHAR(100),
    avatar_url  TEXT,
    industry    VARCHAR(50),
    created_at  TIMESTAMPTZ DEFAULT NOW(),
    updated_at  TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS public.templates (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name         VARCHAR(100) NOT NULL,
    description  TEXT,
    thumbnail_url TEXT,
    industry     VARCHAR(50),
    config       JSONB NOT NULL DEFAULT '[]',
    is_premium   BOOLEAN DEFAULT FALSE,
    created_at   TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS public.portfolios (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id      UUID NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    template_id  UUID REFERENCES public.templates(id),
    title        VARCHAR(150) NOT NULL,
    slug         VARCHAR(100) UNIQUE NOT NULL,
    status       VARCHAR(20) DEFAULT 'draft',
    custom_domain VARCHAR(255),
    theme_config JSONB,
    seo_config   JSONB,
    created_at   TIMESTAMPTZ DEFAULT NOW(),
    updated_at   TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS public.portfolio_blocks (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    portfolio_id  UUID NOT NULL REFERENCES public.portfolios(id) ON DELETE CASCADE,
    block_type   VARCHAR(50) NOT NULL,
    sort_order   INTEGER NOT NULL,
    is_visible   BOOLEAN DEFAULT TRUE,
    content      JSONB NOT NULL DEFAULT '{}',
    created_at   TIMESTAMPTZ DEFAULT NOW(),
    updated_at   TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS public.media (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id      UUID NOT NULL REFERENCES public.profiles(id) ON DELETE CASCADE,
    portfolio_id UUID REFERENCES public.portfolios(id),
    file_name    VARCHAR(255) NOT NULL,
    storage_path TEXT NOT NULL,
    mime_type    VARCHAR(100),
    size_bytes   BIGINT,
    created_at   TIMESTAMPTZ DEFAULT NOW()
);

ALTER TABLE public.portfolios ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS "Users manage own portfolios" ON public.portfolios;
CREATE POLICY "Users manage own portfolios" ON public.portfolios FOR ALL USING (auth.uid() = user_id);
DROP POLICY IF EXISTS "Public read published portfolios" ON public.portfolios;
CREATE POLICY "Public read published portfolios" ON public.portfolios FOR SELECT USING (status = 'published');
ALTER TABLE public.profiles ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS "Public read profiles" ON public.profiles;
CREATE POLICY "Public read profiles" ON public.profiles FOR SELECT USING (true);
DROP POLICY IF EXISTS "Users update own profile" ON public.profiles;
CREATE POLICY "Users update own profile" ON public.profiles FOR ALL USING (auth.uid() = id);
ALTER TABLE public.templates ENABLE ROW LEVEL SECURITY;
CREATE POLICY "Public read templates" ON public.templates FOR SELECT USING (true);
ALTER TABLE public.portfolio_blocks ENABLE ROW LEVEL SECURITY;
CREATE POLICY "Blocks via portfolio" ON public.portfolio_blocks FOR ALL USING (
  EXISTS (SELECT 1 FROM public.portfolios p WHERE p.id = portfolio_id AND p.user_id = auth.uid())
);
ALTER TABLE public.media ENABLE ROW LEVEL SECURITY;
CREATE POLICY "Users manage own media" ON public.media FOR ALL USING (auth.uid() = user_id);
