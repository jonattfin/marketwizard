import type { Meta, StoryObj } from "@storybook/nextjs-vite";
import { expect, userEvent, within } from "storybook/test";
import { AccordionWatchlist } from "@/app/watchlist/components/accordion-watchlist";

const watchlists = Array.from({ length: 11 }, (_, index) => ({
  id: `watchlist-${index + 1}`,
  name: `Watchlist ${index + 1}`,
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
} satisfies Meta<typeof AccordionWatchlist>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Paginated: Story = {
  play: async ({ canvasElement }) => {
    const canvas = within(canvasElement);
    await expect(canvas.queryByText("Watchlist 11 | items: [11]")).toBeNull();
    await userEvent.click(canvas.getByText("Watchlist 1 | items: [11]"));
    await expect(canvas.getByText("Asset 1")).toBeInTheDocument();
    await expect(canvas.queryByText("Asset 11")).toBeNull();
    const itemPagination = canvas.getByLabelText("Watchlist 1 items pagination");
    await userEvent.click(within(itemPagination).getByRole("button", { name: "Next page" }));
    await expect(canvas.getByText("Asset 11")).toBeInTheDocument();
    await expect(canvas.queryByText("Asset 1")).toBeNull();
    const listPagination = canvas.getByLabelText("Watchlists pagination");
    await userEvent.click(within(listPagination).getByRole("button", { name: "Next page" }));
    await expect(canvas.getByText("Watchlist 11 | items: [11]")).toBeInTheDocument();
    await expect(canvas.queryByText("Watchlist 1 | items: [11]")).toBeNull();
  },
};