"use client";

import { useQuery } from "@apollo/client/react";
import { Breadcrumb, Grid, Heading, Text } from "@chakra-ui/react";
import { StockDetailDocument } from "@/gql/generated";
import Loading from "@/shared/loading";

export function StockDetails({ symbol }: Readonly<{ symbol: string }>) {
  const query = useQuery(StockDetailDocument, {
    variables: { symbol: decodeURIComponent(symbol).toUpperCase() },
  });

  if (query.loading) return <Loading />;
  if (query.error) return <Text color="red.500">Unable to load stock details.</Text>;
  const stock = query.data?.stock;
  if (!stock) return <Text>Stock not found.</Text>;

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item><Breadcrumb.Link href="/">Home</Breadcrumb.Link></Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item><Breadcrumb.Link href="/stocks">Stocks</Breadcrumb.Link></Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item><Breadcrumb.CurrentLink>{stock.symbol}</Breadcrumb.CurrentLink></Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Heading mt="6">{stock.name} ({stock.symbol})</Heading>
      <Text mt="2" color="fg.muted">{stock.exchange} | {stock.currency}</Text>
      <Grid as="dl" mt="6" templateColumns={{ base: "1fr", md: "repeat(2, 1fr)" }} gap="4">
        {[
          ["Sector", stock.sector],
          ["Industry", stock.industry],
        ].map(([label, value]) => (
          <div key={label}>
            <Text as="dt" fontWeight="bold">{label}</Text>
            <Text as="dd">{value}</Text>
          </div>
        ))}
      </Grid>
      {stock.description && <Text mt="6">{stock.description}</Text>}
      <Text mt="6">Live price and chart data require a licensed market-data provider.</Text>
    </>
  );
}
