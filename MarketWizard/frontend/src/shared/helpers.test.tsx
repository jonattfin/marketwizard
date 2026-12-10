import { describe, expect, it } from "vitest";
import { renderToStaticMarkup } from "react-dom/server";
import { ChakraProvider, defaultSystem } from "@chakra-ui/react";
import { lastUpdatedAt } from "./helpers";

describe("lastUpdatedAt", () => {
  const render = (date?: Date) =>
    renderToStaticMarkup(
      <ChakraProvider value={defaultSystem}>
        {lastUpdatedAt(date)}
      </ChakraProvider>,
    );

  it("does not claim a missing or invalid timestamp is current", () => {
    expect(render()).toContain("Update time unavailable");
    expect(render(new Date("invalid"))).toContain("Update time unavailable");
  });

  it("shows a valid update timestamp", () => {
    expect(render(new Date(2024, 0, 2, 15, 4))).toContain(
      "Updated at: Jan 2, 2024 3:04 PM",
    );
  });
});
