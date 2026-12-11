"use client";

import { useQuery } from "@apollo/client/react";
import { Breadcrumb, Button, Card, Grid, HStack, Input, Text } from "@chakra-ui/react";
import Link from "next/link";
import { useState } from "react";
import { StockPageDocument } from "@/gql/generated";
import Loading from "@/shared/loading";

export function StockList() {
  const [pageNumber, setPageNumber] = useState(1);
  const [search, setSearch] = useState("");
  const pageSize = 10;
  const query = useQuery(StockPageDocument, {
    variables: { pageNumber, pageSize, search: search || null },
  });

  if (query.loading && !query.data) return <Loading />;
  if (query.error || !query.data) return <Text color="red.500">Unable to load stocks.</Text>;

  const result = query.data.stockPage;
  const pageCount = Math.max(1, Math.ceil(result.numberOfStocks / pageSize));

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item><Breadcrumb.Link href="/">Home</Breadcrumb.Link></Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item><Breadcrumb.CurrentLink>Stocks</Breadcrumb.CurrentLink></Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Text mt="4" fontSize="2xl" fontWeight="bold">Discover stocks</Text>
      <Input
        my="4"
        aria-label="Search stocks"
        placeholder="Search symbol, name or sector"
        value={search}
        onChange={(event) => {
          setSearch(event.target.value);
          setPageNumber(1);
        }}
      />
      <Text mb="4">{result.numberOfStocks} stocks found</Text>
      {result.numberOfStocks === 0 && <Text>No stocks match your search.</Text>}
      <Grid templateColumns={{ base: "1fr", md: "repeat(2, 1fr)", lg: "repeat(3, 1fr)" }} gap="6">
        {result.items.map((stock) => (
          <Link key={stock.symbol} href={`/stocks/${encodeURIComponent(stock.symbol)}`}>
            <Card.Root variant="subtle" height="full">
              <Card.Body gap="2">
                <Card.Title>{stock.symbol}</Card.Title>
                <Text fontWeight="medium">{stock.name}</Text>
                <Text>{stock.exchange} | {stock.sector}</Text>
                <Text color="fg.muted">{stock.industry}</Text>
              </Card.Body>
            </Card.Root>
          </Link>
        ))}
      </Grid>
      <HStack mt="6" justify="center" aria-label="Stock pagination">
        <Button disabled={query.loading || pageNumber <= 1} onClick={() => setPageNumber((page) => page - 1)}>Previous</Button>
        <Text>Page {pageNumber} of {pageCount}</Text>
        <Button disabled={query.loading || pageNumber >= pageCount} onClick={() => setPageNumber((page) => page + 1)}>Next</Button>
      </HStack>
    </>
  );
}
