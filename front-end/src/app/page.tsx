"use client";

import { getGoogleLoginUrl } from "@/lib/api/auth.api";

export default function Home() {
  const handleGoogleLogin = () => {
    const url = getGoogleLoginUrl("/dashboard");
    if (typeof window !== "undefined") {
      window.location.href = url;
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-b from-zinc-50 to-zinc-100 text-zinc-900 dark:from-black dark:to-zinc-950 dark:text-zinc-50">
      <div className="mx-auto flex min-h-screen max-w-6xl flex-col px-6 py-8">
        <header className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-zinc-900 text-sm font-semibold text-zinc-50 dark:bg-zinc-50 dark:text-zinc-900">
              UP
            </div>
            <span className="text-sm font-medium tracking-tight text-zinc-600 dark:text-zinc-300">
              Utility Portfolio
            </span>
          </div>
          <nav className="flex items-center gap-4 text-sm text-zinc-600 dark:text-zinc-300">
            <a href="#features" className="hover:text-zinc-900 dark:hover:text-zinc-50">
              Tính năng
            </a>
            <a href="#industries" className="hover:text-zinc-900 dark:hover:text-zinc-50">
              Ngành nghề
            </a>
            <a href="#demo" className="hover:text-zinc-900 dark:hover:text-zinc-50">
              Demo
            </a>
            <a
              href="/dashboard"
              className="rounded-full bg-zinc-900 px-4 py-2 text-xs font-semibold text-zinc-50 shadow-sm transition hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-900 dark:hover:bg-zinc-200"
            >
              Vào dashboard
            </a>
          </nav>
        </header>

        <main className="mt-16 grid flex-1 gap-10 md:grid-cols-[minmax(0,1.2fr)_minmax(0,1fr)] md:items-center">
          <section className="space-y-8">
            <p className="inline-flex items-center gap-2 rounded-full border border-zinc-200 bg-white px-3 py-1 text-xs font-medium text-zinc-600 shadow-sm dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-300">
              Xây dựng portfolio đa ngành nhanh chóng
            </p>
            <div className="space-y-4">
              <h1 className="text-balance text-3xl font-semibold leading-tight tracking-tight sm:text-4xl md:text-5xl">
                Trình dựng portfolio online cho{" "}
                <span className="bg-gradient-to-r from-indigo-500 to-sky-500 bg-clip-text text-transparent">
                  IT, ngân hàng, designer, photographer…
                </span>
              </h1>
              <p className="max-w-xl text-sm leading-relaxed text-zinc-600 dark:text-zinc-400 sm:text-base">
                Đăng nhập bằng Google, kéo thả block, tùy chỉnh nội dung và xuất bản
                portfolio trên subdomain hoặc đường dẫn riêng chỉ trong vài phút.
              </p>
            </div>
            <div className="flex flex-wrap items-center gap-4">
              <button
                type="button"
                onClick={handleGoogleLogin}
                className="rounded-full bg-zinc-900 px-5 py-2.5 text-sm font-semibold text-zinc-50 shadow-sm transition hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-900 dark:hover:bg-zinc-200"
              >
                Đăng nhập với Google
              </button>
              <button
                type="button"
                className="rounded-full border border-zinc-300 px-5 py-2.5 text-sm font-medium text-zinc-700 transition hover:border-zinc-400 hover:bg-zinc-100 dark:border-zinc-700 dark:text-zinc-200 dark:hover:border-zinc-500 dark:hover:bg-zinc-900"
              >
                Xem demo editor
              </button>
            </div>
            <div className="grid grid-cols-2 gap-4 text-xs text-zinc-600 dark:text-zinc-400 sm:text-sm md:max-w-md">
              <div>
                <div className="font-semibold text-zinc-900 dark:text-zinc-50">
                  Drag & drop editor
                </div>
                <p>Kéo thả block, ấn dấu + để thêm section, chỉnh sửa trực quan.</p>
              </div>
              <div>
                <div className="font-semibold text-zinc-900 dark:text-zinc-50">
                  Nhiều template ngành nghề
                </div>
                <p>Template riêng cho dev, finance, creative, photographer…</p>
              </div>
            </div>
          </section>

          <section
            id="demo"
            className="relative hidden h-[440px] overflow-hidden rounded-2xl border border-zinc-200 bg-white shadow-lg shadow-zinc-900/5 dark:border-zinc-800 dark:bg-zinc-950 md:block"
          >
            <div className="flex h-9 items-center gap-2 border-b border-zinc-200 px-4 dark:border-zinc-800">
              <div className="flex gap-1.5">
                <span className="h-2.5 w-2.5 rounded-full bg-red-400" />
                <span className="h-2.5 w-2.5 rounded-full bg-amber-300" />
                <span className="h-2.5 w-2.5 rounded-full bg-emerald-400" />
              </div>
              <span className="ml-3 text-xs text-zinc-500 dark:text-zinc-400">
                Editor demo
              </span>
            </div>
            <div className="flex h-full">
              <div className="flex w-40 flex-col gap-2 border-r border-zinc-100 bg-zinc-50 p-3 text-xs dark:border-zinc-800 dark:bg-zinc-900">
                <div className="mb-2 text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
                  Blocks
                </div>
                <div className="space-y-1.5">
                  <div className="cursor-default rounded-md bg-white px-2 py-1.5 shadow-sm dark:bg-zinc-950">
                    Hero
                  </div>
                  <div className="cursor-default rounded-md bg-white px-2 py-1.5 shadow-sm dark:bg-zinc-950">
                    About
                  </div>
                  <div className="cursor-default rounded-md bg-white px-2 py-1.5 shadow-sm dark:bg-zinc-950">
                    Experience
                  </div>
                  <div className="cursor-default rounded-md bg-white px-2 py-1.5 shadow-sm dark:bg-zinc-950">
                    Projects
                  </div>
                  <div className="cursor-default rounded-md bg-white px-2 py-1.5 shadow-sm dark:bg-zinc-950">
                    Gallery
                  </div>
                </div>
              </div>

              <div className="flex-1 bg-gradient-to-b from-zinc-50 to-white p-4 dark:from-zinc-950 dark:to-zinc-900">
                <div className="mb-2 flex items-center justify-between text-xs text-zinc-500">
                  <span>Canvas</span>
                  <span>Viewport: Desktop</span>
                </div>
                <div className="mx-auto h-full max-w-sm space-y-3 rounded-xl bg-white p-4 shadow-md dark:bg-black">
                  <div className="space-y-1 rounded-lg border border-dashed border-zinc-300 p-3 text-xs dark:border-zinc-700">
                    <div className="mb-1 flex items-center justify-between">
                      <span className="text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
                        Hero section
                      </span>
                      <span className="h-6 w-6 cursor-pointer rounded-full border border-zinc-300 text-center text-base leading-6 text-zinc-500 dark:border-zinc-700">
                        +
                      </span>
                    </div>
                    <div className="h-7 w-24 rounded-full bg-zinc-200 dark:bg-zinc-800" />
                    <div className="h-4 w-40 rounded-full bg-zinc-100 dark:bg-zinc-900" />
                  </div>
                  <div className="space-y-2 rounded-lg border border-dashed border-zinc-300 p-3 text-xs dark:border-zinc-700">
                    <div className="mb-1 flex items-center justify-between">
                      <span className="text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
                        Experience
                      </span>
                      <span className="h-6 w-6 cursor-pointer rounded-full border border-zinc-300 text-center text-base leading-6 text-zinc-500 dark:border-zinc-700">
                        +
                      </span>
                    </div>
                    <div className="space-y-1">
                      <div className="h-4 w-32 rounded-full bg-zinc-200 dark:bg-zinc-800" />
                      <div className="h-3 w-48 rounded-full bg-zinc-100 dark:bg-zinc-900" />
                      <div className="h-3 w-40 rounded-full bg-zinc-100 dark:bg-zinc-900" />
                    </div>
                  </div>
                  <button className="mt-3 w-full rounded-full bg-zinc-900 py-2 text-xs font-semibold text-zinc-50 dark:bg-zinc-50 dark:text-zinc-900">
                    Xem trước portfolio
                  </button>
                </div>
              </div>

              <div className="hidden w-56 flex-col border-l border-zinc-100 bg-zinc-50 p-3 text-xs text-zinc-600 dark:border-zinc-800 dark:bg-zinc-900 dark:text-zinc-300 lg:flex">
                <div className="mb-2 text-[11px] font-semibold uppercase tracking-wide text-zinc-500">
                  Thuộc tính
                </div>
                <div className="space-y-3">
                  <div>
                    <div className="mb-1 text-[11px] font-medium text-zinc-500">
                      Tiêu đề
                    </div>
                    <div className="h-7 rounded-md border border-zinc-300 bg-white px-2 text-[11px] leading-7 text-zinc-700 dark:border-zinc-700 dark:bg-zinc-950 dark:text-zinc-200">
                      Senior Backend Developer
                    </div>
                  </div>
                  <div>
                    <div className="mb-1 text-[11px] font-medium text-zinc-500">
                      Màu chủ đạo
                    </div>
                    <div className="flex items-center gap-2">
                      <span className="h-6 w-6 rounded-md bg-indigo-500" />
                      <span className="h-6 w-6 rounded-md bg-emerald-500" />
                      <span className="h-6 w-6 rounded-md bg-amber-500" />
                    </div>
                  </div>
                  <div>
                    <div className="mb-1 text-[11px] font-medium text-zinc-500">
                      Bố cục
                    </div>
                    <div className="flex gap-2">
                      <div className="h-8 flex-1 rounded-md border border-zinc-300 bg-white dark:border-zinc-700 dark:bg-zinc-950" />
                      <div className="h-8 flex-1 rounded-md border border-zinc-300 bg-white dark:border-zinc-700 dark:bg-zinc-950" />
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </section>
        </main>

        <footer className="mt-10 border-t border-zinc-200 pt-4 text-xs text-zinc-500 dark:border-zinc-800 dark:text-zinc-400">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <span>© {new Date().getFullYear()} Utility Portfolio.</span>
            <span>SSO Google • Drag & Drop editor • Public portfolio URL</span>
          </div>
        </footer>
      </div>
    </div>
  );
}
