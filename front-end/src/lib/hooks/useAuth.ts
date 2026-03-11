"use client";

import { useEffect } from "react";
import { getSupabaseBrowser } from "../supabase/client";
import { getMe } from "../api/user.api";
import { useAuthStore } from "../stores/authStore";

export function useAuth() {
  const { user, setUser, isLoading, setLoading } = useAuthStore();

  useEffect(() => {
    const supabase = getSupabaseBrowser();
    const {
      data: { subscription },
    } = supabase.auth.onAuthStateChange(async (event, session) => {
      if (event === "SIGNED_OUT") {
        setUser(null);
        setLoading(false);
        return;
      }
      if (!session?.access_token) {
        setLoading(false);
        return;
      }
      const res = await getMe();
      if (res.success && res.data) setUser(res.data);
      else if (event === "INITIAL_SESSION") setUser(null);
      setLoading(false);
    });

    (async () => {
      const { data } = await supabase.auth.getSession();
      if (data.session) {
        const res = await getMe();
        if (res.success && res.data) setUser(res.data);
      }
      setLoading(false);
    })();

    return () => subscription.unsubscribe();
  }, [setUser, setLoading]);

  return { user, isLoading };
}
