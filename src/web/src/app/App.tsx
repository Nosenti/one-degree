import { HealthBadge } from "../features/health/HealthBadge";
import { CreateProfileForm } from "../features/profiles/CreateProfileForm";

export function App() {
  return (
    <main className="mx-auto grid max-w-2xl gap-5 px-5 pt-8 pb-16">
      <header className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-2.5 font-display text-[22px] font-extrabold">
          <div className="size-9 rounded-[11px] bg-accent" aria-hidden />
          One<span className="text-accent">·</span>Degree
        </div>
        <HealthBadge />
      </header>
      <CreateProfileForm />
    </main>
  );
}
