import { cookies } from "next/headers";

const supabaseUrl = process.env.NEXT_PUBLIC_SUPABASE_URL ?? "";
const supabaseAnonKey = process.env.NEXT_PUBLIC_SUPABASE_ANON_KEY ?? "";

export async function createServerSupabaseClient() {
  const cookieStore = await cookies();
  const token = cookieStore.get("sb-access-token")?.value;
  return { url: supabaseUrl, anonKey: supabaseAnonKey, token: token ?? "" };
}
