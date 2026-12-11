import { ChakraProvider, defaultSystem } from "@chakra-ui/react";
import { renderToStaticMarkup } from "react-dom/server";
import { describe, expect, it } from "vitest";
import { StockOverview } from "./stock-overview";

function render(stock: Parameters<typeof StockOverview>[0]["stock"]) {
  return renderToStaticMarkup(
    <ChakraProvider value={defaultSystem}>
      <StockOverview stock={stock} />
    </ChakraProvider>,
  );
}

describe("stock overview", () => {
  it("renders catalog company info and unavailable metrics", () => {
    const html = render({
      __typename: "StockDetailDto",
      symbol: "AAPL",
      name: "Apple Inc.",
      exchange: "NASDAQ",
      sector: "Technology",
      industry: "Consumer Electronics",
      currency: "USD",
      description: "Test company description",
      imageUrl: null,
      overview: null,
    });

    expect(html).toContain("Key stats");
    expect(html).toContain("Upcoming earnings");
    expect(html).toContain("Employees");
    expect(html).toContain("Company info");
    expect(html).toContain("Technology");
    expect(html).toContain("Consumer Electronics");
    expect(html).toContain("Test company description");
  });

  it("formats positive employee change and safe external website", () => {
    const html = render({
      __typename: "StockDetailDto",
      symbol: "AAPL",
      name: "Apple Inc.",
      exchange: "NASDAQ",
      sector: "Technology",
      industry: "Consumer Electronics",
      currency: "USD",
      description: null,
      imageUrl: null,
      overview: {
        __typename: "StockOverviewDto",
        marketCapitalization: 1_000_000_000,
        dividendYield: null,
        priceToEarningsTtm: 20.64,
        basicEpsTtm: 4.1,
        netIncome: null,
        revenue: 508_000_000,
        sharesFloat: 95_730_000,
        beta1y: 1.87,
        nextReportDate: null,
        reportPeriod: "Q3 2026",
        epsEstimate: 0.91,
        revenueEstimate: null,
        employeeCount: 4020,
        employeeChange: 11.63,
        revenuePerEmployee: null,
        netIncomePerEmployee: null,
        ceo: "Test CEO",
        headquarters: "Test City",
        foundedYear: 2012,
        ipoDate: null,
        website: "https://example.com",
        cfiCode: "ESVUFR",
        isin: "TEST123",
        dataSource: "Test source",
        asOf: "2026-12-11T00:00:00Z",
      },
    });

    expect(html).toContain("+11.63%");
    expect(html).toContain('href="https://example.com/"');
    expect(html).toContain('target="_blank"');
    expect(html).toContain('rel="noopener noreferrer"');
  });
});
