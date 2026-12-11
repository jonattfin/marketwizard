"use client";

import { useQuery } from "@apollo/client/react";
import { Breadcrumb, Stack } from "@chakra-ui/react";
import { AllocationTable } from "@/app/lazy-portfolios/[id]/components/allocation-table";
import { LazyPortfolioByIdDocument } from "@/gql/generated";
import { normalizePortfolio } from "@/shared/api-data";
import Loading from "@/shared/loading";

export type LazyPortfolioDetailsType = {
  id: string;
};

export default function LazyPortfolioDetails({
  id,
}: Readonly<LazyPortfolioDetailsType>) {
  const query = useQuery(LazyPortfolioByIdDocument, {
    variables: { id: Number(id) },
  });
  const portfolioData = query.data?.lazyPortfolioById;
  const portfolio = portfolioData ? normalizePortfolio(portfolioData) : null;

  if (query.loading) return <Loading />;
  if (query.error || !portfolio) return `Page ${query.error}`;

  return (
    <Stack>
      <div>&nbsp;</div>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/lazy-portfolios">
              Lazy Portfolios
            </Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink data-testid={"portfolio-title"}>
              {portfolio?.name}
            </Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <div>&nbsp;</div>
      <div>{portfolio?.description}</div>
      <div>&nbsp;</div>
      <AllocationTable
        key={portfolio.id}
        portfolioId={portfolio.id}
        items={portfolio?.items}
      />
      <div>&nbsp;</div>
    </Stack>
  );
}
