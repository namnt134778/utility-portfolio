const mockPortfolios = [
  {
    id: "1",
    title: "Backend Developer – Fintech",
    role: "IT / Software Engineer",
    slug: "nghia-backend",
    updatedAt: "Hôm qua",
    status: "Đã publish",
  },
  {
    id: "2",
    title: "UI/UX Designer – Behance style",
    role: "Designer",
    slug: "linh-designer",
    updatedAt: "3 ngày trước",
    status: "Nháp",
  },
  {
    id: "3",
    title: "Wedding Photographer – Minimal",
    role: "Photographer",
    slug: "tuan-photo",
    updatedAt: "1 tuần trước",
    status: "Đã publish",
  },
];

export default function DashboardPage() {
  return (
    <div className="min-h-screen bg-zinc-50 text-zinc-900 dark:bg-black dark:text-zinc-50">
      <div className="mx-auto flex min-h-screen max-w-6xl flex-col px-6 py-8">
        <header className="mb-8 flex items-center justify-between">
          <div>
            <h1 className="text-xl font-semibold tracking-tight">
              Dashboard portfolio
            </h1>
            <p className="mt-1 text-sm text-zinc-500 dark:text-zinc-400">
              Quản lý tất cả portfolio của bạn theo từng ngành nghề.
            </p>
          </div>
          <button
            type="button"
            className="rounded-full bg-zinc-900 px-4 py-2 text-sm font-semibold text-zinc-50 shadow-sm transition hover:bg-zinc-800 dark:bg-zinc-50 dark:text-zinc-900 dark:hover:bg-zinc-200"
          >
            + Tạo portfolio mới
          </button>
        </header>

        <main className="flex-1 space-y-6">
          <section>
            <h2 className="mb-3 text-sm font-medium text-zinc-600 dark:text-zinc-300">
              Portfolio gần đây
            </h2>
            <div className="grid gap-4 md:grid-cols-3">
              {mockPortfolios.map((p) => (
                <a
                  key={p.id}
                  href={`/editor/${p.id}`}
                  className="group flex flex-col justify-between rounded-2xl border border-zinc-200 bg-white p-4 shadow-sm transition hover:-translate-y-0.5 hover:border-zinc-300 hover:shadow-md dark:border-zinc-800 dark:bg-zinc-950 dark:hover:border-zinc-700"
                >
                  <div className="space-y-2">
                    <div className="inline-flex items-center rounded-full bg-indigo-50 px-2 py-0.5 text-[11px] font-medium text-indigo-600 dark:bg-indigo-500/10 dark:text-indigo-300">
                      {p.role}
                    </div>
                    <h3 className="line-clamp-2 text-sm font-semibold leading-snug">
                      {p.title}
                    </h3>
                    <p className="text-xs text-zinc-500 dark:text-zinc-400">
                      URL: <span className="font-mono text-[11px]">/{p.slug}</span>
                    </p>
                  </div>
                  <div className="mt-4 flex items-center justify-between text-xs text-zinc-500 dark:text-zinc-400">
                    <span>{p.updatedAt}</span>
                    <span className="rounded-full bg-emerald-50 px-2 py-0.5 text-[11px] font-medium text-emerald-600 group-hover:bg-emerald-100 dark:bg-emerald-500/10 dark:text-emerald-300">
                      {p.status}
                    </span>
                  </div>
                </a>
              ))}
            </div>
          </section>

          <section className="rounded-2xl border border-dashed border-zinc-300 bg-zinc-100/60 p-4 text-sm text-zinc-600 dark:border-zinc-800 dark:bg-zinc-900/60 dark:text-zinc-300">
            <p className="font-medium">
              Lưu ý: các dữ liệu hiện tại chỉ là mock UI.
            </p>
            <p className="mt-1 text-xs">
              Sau khi kết nối Supabase và BackEnd .NET, phần dashboard này sẽ đọc
              danh sách portfolio thật theo user đăng nhập (SSO Google).
            </p>
          </section>
        </main>
      </div>
    </div>
  );
}

