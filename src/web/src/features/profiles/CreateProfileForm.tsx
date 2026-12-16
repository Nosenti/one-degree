import { useState, type FormEvent } from "react";
import { useCreateProfile } from "./api";

const card = "grid gap-3 rounded-card border border-line bg-surface p-5";
const input = "rounded-xl border border-line bg-white px-3 py-2.5 font-normal outline-none focus:border-accent focus:ring-2 focus:ring-accent-soft";
const label = "grid gap-1.5 text-sm font-semibold text-ink-2";

export function CreateProfileForm() {
  const [displayName, setDisplayName] = useState("");
  const [tagline, setTagline] = useState("");
  const [interests, setInterests] = useState("");
  const createProfile = useCreateProfile();

  function onSubmit(event: FormEvent) {
    event.preventDefault();
    createProfile.mutate({
      displayName,
      tagline: tagline || null,
      interests: interests.split(",").map((i) => i.trim()).filter(Boolean),
    });
  }

  const profile = createProfile.data;

  return (
    <section className={`${card} shadow-card`} aria-labelledby="create-profile-title">
      <h2 id="create-profile-title" className="font-display text-lg font-bold">Create a profile</h2>
      <p className="text-sm text-ink-3">A first vertical slice: React to API to PostgreSQL and back.</p>

      <form onSubmit={onSubmit} className={card}>
        <label className={label}>
          Display name
          <input className={input} value={displayName} onChange={(e) => setDisplayName(e.target.value)} />
        </label>
        <label className={label}>
          Tagline
          <input className={input} value={tagline} onChange={(e) => setTagline(e.target.value)} />
        </label>
        <label className={label}>
          Interests (comma separated)
          <input className={input} value={interests} onChange={(e) => setInterests(e.target.value)} placeholder="espresso, cold swims, jazz" />
        </label>
        <button
          className="justify-self-start rounded-full bg-accent px-4.5 py-2.5 font-bold text-white hover:bg-accent-strong disabled:cursor-progress disabled:opacity-60"
          type="submit"
          disabled={createProfile.isPending}
        >
          {createProfile.isPending ? "Saving…" : "Save profile"}
        </button>
        {createProfile.isError && <p className="text-sm text-danger-ink" role="alert">{createProfile.error.message}</p>}
      </form>

      {profile && (
        <div className={card} aria-live="polite">
          <strong>{profile.displayName}</strong>
          {profile.tagline && <span className="text-sm text-ink-3">{profile.tagline}</span>}
          <div className="flex flex-wrap gap-1.5">
            {profile.interests.map((interest) => (
              <span key={interest} className="rounded-full bg-accent-softer px-2.5 py-1 text-[13px] font-semibold text-accent-ink">
                {interest}
              </span>
            ))}
          </div>
          <span className="text-sm text-ink-3">Saved with id {profile.id}</span>
        </div>
      )}
    </section>
  );
}
