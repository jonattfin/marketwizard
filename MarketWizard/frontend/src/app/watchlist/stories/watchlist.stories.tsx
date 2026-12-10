import type { Meta, StoryObj } from "@storybook/nextjs-vite";
import { delay } from "es-toolkit";
import { HttpResponse, http } from "msw";
import { expect, within } from "storybook/test";
import WatchlistPage from "@/app/watchlist/components/watchlist-page";

const meta = {
  title: "MarketWizard/Watchlist/Watchlist",
  component: WatchlistPage,
  tags: ["autodocs"],
  parameters: {
    // More on how to position stories at: https://storybook.js.org/docs/configure/story-layout
    layout: "fullscreen",
    msw: {
      handlers: [
        http.post("/api/graphql", async ({ request }) => {
          const { query } = (await request.json()) as { query: string };
          if (query.includes("query Session")) {
            return HttpResponse.json({
              data: {
                session: { authenticated: true, email: "test@example.com" },
              },
            });
          }
          return HttpResponse.json({ data: { watchlists: [] } });
        }),
      ],
    },
  },
} satisfies Meta<typeof WatchlistPage>;

export default meta;
type Story = StoryObj<typeof meta>;

// More on component testing: https://storybook.js.org/docs/writing-tests/interaction-testing
export const WithData: Story = {
  play: async ({ canvasElement }) => {
    await delay(1000);

    const canvas = within(canvasElement);
    const selectWatchlist = canvas.getByTestId("watchlist-link");
    await expect(selectWatchlist).toBeDefined();
  },
};
