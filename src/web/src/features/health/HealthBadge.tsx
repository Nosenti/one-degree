import { useQuery } from "@tanstack/react-query";

const pill = "inline-flex items-center rounded-full px-2.5 py-1 text-[13px] font-bold";

/** Shows whether the API can reach its database, using the readiness endpoint. */
export function HealthBadge() {
  const { isSuccess, isPending } = useQuery({
    queryKey: ["health", "ready"],
    queryFn: async () => {
      const response = await fetch("/health/ready");
      if (!response.ok) throw new Error("not ready");
      return true;
    },
    refetchInterval: 10_000,
    retry: false,
  });

  if (isPending) return <span className={`${pill} bg-line text-ink-2`}>Checking API…</span>;
  return isSuccess
    ? <span className={`${pill} bg-success-soft text-success-ink`}>API and database ready</span>
    : <span className={`${pill} bg-accent-softer text-danger-ink`}>API not reachable</span>;
}
