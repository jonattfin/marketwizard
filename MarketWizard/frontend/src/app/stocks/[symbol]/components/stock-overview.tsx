import { Box, Grid, Heading, Link, Text } from "@chakra-ui/react";
import type { StockDetailQuery } from "@/gql/generated";

type Stock = NonNullable<StockDetailQuery["stock"]>;

interface StatItem {
  label: string;
  value: React.ReactNode;
}

function compactNumber(value: number | null | undefined) {
  if (value === null || value === undefined || !Number.isFinite(value))
    return "-";
  if (value === 0) return "0";
  const absolute = Math.abs(value);
  if (absolute >= 1_000_000_000_000)
    return `${trim(value / 1_000_000_000_000)}T`;
  if (absolute >= 1_000_000_000) return `${trim(value / 1_000_000_000)}B`;
  if (absolute >= 1_000_000) return `${trim(value / 1_000_000)}M`;
  if (absolute >= 1_000) return `${trim(value / 1_000)}K`;
  return trim(value);
}

function trim(value: number) {
  return new Intl.NumberFormat(undefined, { maximumFractionDigits: 2 }).format(
    Object.is(value, -0) ? 0 : value,
  );
}

function currency(value: number | null | undefined, currency: string) {
  if (value === null || value === undefined || !Number.isFinite(value))
    return "-";
  return `${compactNumber(value)} ${currency}`;
}

function ratio(value: number | null | undefined) {
  if (value === null || value === undefined || !Number.isFinite(value))
    return "-";
  return trim(value);
}

function percent(value: number | null | undefined) {
  if (value === null || value === undefined || !Number.isFinite(value))
    return "-";
  return `${trim(value)}%`;
}

function date(value: string | null | undefined) {
  if (!value) return "-";
  const parsed = new Date(value);
  if (Number.isNaN(parsed.getTime())) return "-";
  return parsed.toLocaleDateString(undefined, {
    year: "numeric",
    month: "long",
    day: "numeric",
  });
}

function StatGrid({ items }: Readonly<{ items: StatItem[] }>) {
  return (
    <Grid
      as="dl"
      templateColumns={{
        base: "1fr",
        md: "repeat(2, 1fr)",
        lg: "repeat(4, 1fr)",
      }}
      gap={{ base: "5", md: "4" }}
    >
      {items.map((item) => (
        <Box key={item.label} minW="0">
          <Text as="dt" color="fg.muted" fontSize="sm">
            {item.label}
          </Text>
          <Text as="dd" mt="1" fontWeight="semibold" overflowWrap="anywhere">
            {item.value}
          </Text>
        </Box>
      ))}
    </Grid>
  );
}

function OverviewSection({
  title,
  children,
}: Readonly<{ title: string; children: React.ReactNode }>) {
  return (
    <Box as="section" borderTopWidth="1px" borderColor="border" py="5">
      <Heading as="h2" size="lg" mb="5">
        {title}
      </Heading>
      {children}
    </Box>
  );
}

function safeWebsite(value: string | null | undefined) {
  if (!value) return null;
  try {
    const url = new URL(value);
    if (url.protocol !== "http:" && url.protocol !== "https:") return null;
    return url;
  } catch {
    return null;
  }
}

export function StockOverview({ stock }: Readonly<{ stock: Stock }>) {
  const overview = stock.overview;

  const employeeChange =
    overview?.employeeChange === null ||
    overview?.employeeChange === undefined ||
    !Number.isFinite(overview.employeeChange)
      ? "-"
      : `${overview.employeeChange > 0 ? "+" : ""}${trim(overview.employeeChange)}%`;

  const employeeChangeColor =
    overview?.employeeChange !== null &&
    overview?.employeeChange !== undefined &&
    overview.employeeChange > 0
      ? "green.400"
      : overview?.employeeChange !== null &&
          overview?.employeeChange !== undefined &&
          overview.employeeChange < 0
        ? "red.400"
        : undefined;

  const website = safeWebsite(overview?.website);

  return (
    <Box>
      <OverviewSection title="Key stats">
        <StatGrid
          items={[
            {
              label: "Market capitalization",
              value: currency(overview?.marketCapitalization, stock.currency),
            },
            {
              label: "Dividend yield (indicated)",
              value: percent(overview?.dividendYield),
            },
            {
              label: "Price to earnings Ratio (TTM)",
              value: ratio(overview?.priceToEarningsTtm),
            },
            {
              label: "Basic EPS (TTM)",
              value: currency(overview?.basicEpsTtm, stock.currency),
            },
            {
              label: "Net income (FY)",
              value: currency(overview?.netIncome, stock.currency),
            },
            {
              label: "Revenue (FY)",
              value: currency(overview?.revenue, stock.currency),
            },
            {
              label: "Shares float",
              value: compactNumber(overview?.sharesFloat),
            },
            { label: "Beta (1Y)", value: ratio(overview?.beta1y) },
          ]}
        />
      </OverviewSection>

      <OverviewSection title="Upcoming earnings">
        <StatGrid
          items={[
            {
              label: "Next report date",
              value: date(overview?.nextReportDate),
            },
            { label: "Report period", value: overview?.reportPeriod || "-" },
            {
              label: "EPS estimate",
              value: currency(overview?.epsEstimate, stock.currency),
            },
            {
              label: "Revenue estimate",
              value: currency(overview?.revenueEstimate, stock.currency),
            },
          ]}
        />
      </OverviewSection>

      <OverviewSection title="Employees">
        <StatGrid
          items={[
            {
              label: "Employees (FY)",
              value: compactNumber(overview?.employeeCount),
            },
            {
              label: "Change (1Y)",
              value: (
                <Text as="span" color={employeeChangeColor}>
                  {employeeChange}
                </Text>
              ),
            },
            {
              label: "Revenue / Employee (FY)",
              value: currency(overview?.revenuePerEmployee, stock.currency),
            },
            {
              label: "Net income / Employee (FY)",
              value: currency(overview?.netIncomePerEmployee, stock.currency),
            },
          ]}
        />
      </OverviewSection>

      <OverviewSection title="Company info">
        <StatGrid
          items={[
            { label: "Sector", value: stock.sector || "-" },
            { label: "Industry", value: stock.industry || "-" },
            { label: "CEO", value: overview?.ceo || "-" },
            { label: "Headquarters", value: overview?.headquarters || "-" },
            {
              label: "Founded",
              value: overview?.foundedYear?.toString() || "-",
            },
            { label: "IPO date", value: date(overview?.ipoDate) },
            {
              label: "Website",
              value: website ? (
                <Link
                  href={website.href}
                  target="_blank"
                  rel="noopener noreferrer"
                  color="blue.400"
                >
                  {website.hostname.replace(/^www\./, "")}
                </Link>
              ) : (
                overview?.website || "-"
              ),
            },
            { label: "CFI code", value: overview?.cfiCode || "-" },
            { label: "ISIN", value: overview?.isin || "-" },
          ]}
        />
        {stock.description && (
          <Text mt="6" lineHeight="tall">
            {stock.description}
          </Text>
        )}
        {overview?.dataSource && (
          <Text mt="4" fontSize="xs" color="fg.muted">
            Data source: {overview.dataSource}
            {overview.asOf ? ` | As of ${date(overview.asOf)}` : ""}
          </Text>
        )}
      </OverviewSection>
    </Box>
  );
}
