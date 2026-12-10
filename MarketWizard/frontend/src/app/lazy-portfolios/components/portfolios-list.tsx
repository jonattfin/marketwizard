"use client";

import { useQuery } from "@apollo/client/react";
import {
  Breadcrumb,
  Button,
  Center,
  Flex,
  HStack,
  Separator,
  Switch,
  Text,
} from "@chakra-ui/react";
import { useState } from "react";
import LazyPortfoliosCards from "@/app/lazy-portfolios/components/lazy-portfolios-cards";
import { PortfoliosTable } from "@/app/lazy-portfolios/components/portfolios-table";
import { LazyPortfolioConnectionDocument } from "@/gql/generated";
import { normalizePortfolio } from "@/shared/api-data";
import Loading from "@/shared/loading";

export default function LazyPortfoliosList() {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const pageSize = 10;
  const [view, setView] = useState(true);

  const query = useQuery(LazyPortfolioConnectionDocument, {
    variables: { first: pageSize, after: cursors[cursors.length - 1] },
  });
  const { loading, error } = query;
  const connection = query.data?.lazyPortfolioConnection;
  const data = connection
    ? {
        ...connection,
        nodes: (connection.nodes ?? []).map(normalizePortfolio),
      }
    : undefined;

  if (loading && !data) return <Loading />;
  if (error || !data)
    return <Text color="red.500">Unable to load lazy portfolios.</Text>;

  const items = data.nodes;

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink data-testid={"lazy-portfolio-link"}>
              Lazy Portfolios
            </Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <div>&nbsp;</div>

      <Text textStyle={"m"} color={"gray.500"}>
        A Lazy Portfolio is a collection of investments that requires very
        little maintenance. It’s the typical passive investing strategy, for
        long-term investors, with time horizons of more than 10 years. It’s
        called lazy because you don’t actively manage your portfolio. It’s the
        so called buy and hold investing strategy, designed to achieve a
        long-term financial independence. That means no active trading, no
        checking your stocks every day, and no paying some hedge fund manager
        (who won’t beat the market anyway) to handle your money.
      </Text>
      <div>&nbsp;</div>
      <Flex justify="flex-end">
        <Switch.Root checked={view} onCheckedChange={(e) => setView(e.checked)}>
          <Switch.HiddenInput />
          <Switch.Control>
            <Switch.Thumb />
          </Switch.Control>
          <Switch.Label>Change view</Switch.Label>
        </Switch.Root>
      </Flex>
      <div>&nbsp;</div>
      {view ? (
        <PortfoliosTable items={items} />
      ) : (
        <LazyPortfoliosCards portfolios={items} />
      )}
      <div>&nbsp;</div>
      <Separator />
      <Center mt="4">
        <HStack aria-label="Lazy portfolios pagination">
          <Button
            disabled={loading || cursors.length === 1}
            onClick={() => setCursors((previous) => previous.slice(0, -1))}
          >
            Previous
          </Button>
          <Text>
            Page {cursors.length} · {data.totalCount} portfolios
          </Text>
          <Button
            disabled={
              loading || !data.pageInfo.hasNextPage || !data.pageInfo.endCursor
            }
            onClick={() => {
              const cursor = data.pageInfo.endCursor;
              if (cursor) setCursors((previous) => [...previous, cursor]);
            }}
          >
            Next
          </Button>
        </HStack>
      </Center>
    </>
  );
}
