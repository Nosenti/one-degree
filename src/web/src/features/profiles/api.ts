import { useMutation } from "@tanstack/react-query";
import { request } from "../../lib/api";

export interface Profile {
  id: string;
  displayName: string;
  tagline: string | null;
  interests: string[];
  createdAt: string;
}

export interface CreateProfileInput {
  displayName: string;
  tagline: string | null;
  interests: string[];
}

export function useCreateProfile() {
  return useMutation({
    mutationFn: (input: CreateProfileInput) =>
      request<Profile>("/api/profiles", { method: "POST", body: JSON.stringify(input) }),
  });
}
