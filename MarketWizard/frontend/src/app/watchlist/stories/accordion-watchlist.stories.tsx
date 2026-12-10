import type { Meta, StoryObj } from "@storybook/nextjs-vite";
import { expect, userEvent, within } from "storybook/test";
import { HttpResponse, http } from "msw";
import { AccordionWatchlist } from "@/app/watchlist/components/accordion-watchlist";

const watchlists = Array.from({ length: 10 }, (_, index) => ({
  id: `watchlist-${index + 1}`,
  name: `Watchlist ${index + 1}`,
  itemsConnection: { totalCount: 11 },
  items: Array.from({ length: 11 }, (_, itemIndex) => ({
    id: `item-${itemIndex + 1}`,
    name: `Asset ${itemIndex + 1}`,
    ticker: `TICKER${itemIndex + 1}`,
    description: "",
  })),
}));

const meta = {
  title: "MarketWizard/Watchlist/Pagination",
  component: AccordionWatchlist,
  args: {
    watchlists,
    handleUpdate: async () => {},
    handleDelete: async () => {},
  },
  parameters: {
    msw: { handlers: [http.post("/api/graphql", async ({ request }) => {
      const { variables } = await request.json() as { variables: { id: string; after: string | null } };
      const list = watchlists.find((item) => item.id === variables.id)!;
      const start = variables.after ? 10 : 0;
      return HttpResponse.json({ data: { watchlist: { itemsConnection: {
        nodes: list.items.slice(start, start + 10), totalCount: 11,
        pageInfo: { hasNextPage: start === 0, endCursor: start === 0 ? "next" : null },
      } } } });
    })] },
  },
} satisfies Meta<typeof AccordionWatchlist>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Paginated: Story = {
  play: async ({ canvasElement }) => {
    const canvas = within(canvasElement);
    await userEvent.click(canvas.getByText("Watchlist 1 | items: [11]"));
    await expect(await canvas.findByText("Asset 1")).toBeInTheDocument();
    await expect(canvas.queryByText("Asset 11")).toBeNull();
    const itemPagination = canvas.getByLabelText("Watchlist 1 items pagination");
    await userEvent.click(within(itemPagination).getByRole("button", { name: "Next page" }));
    await expect(await canvas.findByText("Asset 11")).toBeInTheDocument();
    await expect(canvas.queryByText("Asset 1")).toBeNull();
  },
};