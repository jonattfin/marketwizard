"use client";

import { useQuery } from "@apollo/client/react";
import { Breadcrumb, Heading, Tabs, Text } from "@chakra-ui/react";
import { StockOverview } from "@/app/stocks/[symbol]/components/stock-overview";
import { StockDetailDocument } from "@/gql/generated";
import Loading from "@/shared/loading";

export function StockDetails({ symbol }: Readonly<{ symbol: string }>) {
  const query = useQuery(StockDetailDocument, {
    variables: { symbol: decodeURIComponent(symbol).toUpperCase() },
  });

  if (query.loading) return <Loading />;
  if (query.error)
    return <Text color="red.500">Unable to load stock details.</Text>;
  const stock = query.data?.stock;
  if (!stock) return <Text>Stock not found.</Text>;

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/stocks">Stocks</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>{stock.symbol}</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Heading mt="6">
        {stock.name} ({stock.symbol})
      </Heading>
      <Text mt="2" color="fg.muted">
        {stock.exchange} | {stock.currency}
      </Text>
      <Tabs.Root mt="6" defaultValue="overview" lazyMount unmountOnExit>
        <Tabs.List>
          <Tabs.Trigger value="overview">Overview</Tabs.Trigger>
        </Tabs.List>
        <Tabs.Content value="overview" px="0" pt="6">
          <StockOverview stock={stock} />
        </Tabs.Content>
      </Tabs.Root>
    </>
  );
}
