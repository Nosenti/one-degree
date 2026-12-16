import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { afterEach, describe, expect, it, vi } from "vitest";
import { CreateProfileForm } from "./CreateProfileForm";

function renderForm() {
  const client = new QueryClient({ defaultOptions: { mutations: { retry: false } } });
  return render(
    <QueryClientProvider client={client}>
      <CreateProfileForm />
    </QueryClientProvider>,
  );
}

describe("CreateProfileForm", () => {
  afterEach(() => vi.unstubAllGlobals());

  it("posts the profile and shows the saved interests", async () => {
    const fetchMock = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({ id: "1", displayName: "Maya", tagline: null, interests: ["pottery", "espresso"], createdAt: "2026-12-16T08:00:00Z" }),
        { status: 201 },
      ),
    );
    vi.stubGlobal("fetch", fetchMock);

    renderForm();
    await userEvent.type(screen.getByLabelText("Display name"), "Maya");
    await userEvent.type(screen.getByLabelText(/Interests/), "pottery, espresso");
    await userEvent.click(screen.getByRole("button", { name: "Save profile" }));

    expect(await screen.findByText("espresso")).toBeInTheDocument();
    const [, init] = fetchMock.mock.calls[0] as [string, RequestInit];
    expect(JSON.parse(init.body as string)).toEqual({ displayName: "Maya", tagline: null, interests: ["pottery", "espresso"] });
  });

  it("shows the API's problem detail on failure", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(
      new Response(JSON.stringify({ title: "Profile.DisplayNameRequired", detail: "Display name is required." }), { status: 400 }),
    ));

    renderForm();
    await userEvent.click(screen.getByRole("button", { name: "Save profile" }));

    expect(await screen.findByRole("alert")).toHaveTextContent("Display name is required.");
  });
});
