"use client";

import { useEffect } from "react";
import { useSearchParams } from "next/navigation";
import { getGoogleLoginUrl } from "@/lib/api/auth.api";

export default function LoginPage() {
  const searchParams = useSearchParams();
  const redirect = searchParams.get("redirect") ?? "/dashboard";

  useEffect(() => {
    const url = getGoogleLoginUrl(redirect);
    if (typeof window !== "undefined") {
      window.location.href = url;
    }
  }, [redirect]);

  return (
    <div className="flex min-h-screen items-center justify-center bg-zinc-50 text-zinc-900 dark:bg-black dark:text-zinc-50">
      <div className="w-full max-w-sm rounded-2xl border border-zinc-200 bg-white p-6 text-sm text-zinc-600 shadow-sm dark:border-zinc-800 dark:bg-zinc-950 dark:text-zinc-300">
        <h1 className="text-lg font-semibold tracking-tight text-zinc-900 dark:text-zinc-50">
          Đang chuyển hướng đăng nhập Google...
        </h1>
        <p className="mt-2 text-xs">
          Vui lòng chờ trong giây lát. Nếu trình duyệt không tự chuyển, hãy thử
          reload lại trang.
        </p>
      </div>
    </div>
  );
}

