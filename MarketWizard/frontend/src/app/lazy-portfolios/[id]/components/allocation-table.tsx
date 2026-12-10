"use client";

import { Stack, Table, Text } from "@chakra-ui/react";
import Link from "next/link";
import { AllocationSunburst } from "@/app/lazy-portfolios/[id]/components/allocation-sunburst";
import type { LazyPortfolioItemType } from "@/shared/types";
import { HoldingsPageControls, useHoldingsPage } from "./holdings-page";

type AllocationTableType = {
  items: LazyPortfolioItemType[];
  portfolioId: number;
};

export const AllocationTable = ({
  items = [],
  portfolioId,
}: AllocationTableType) => {
  const page = useHoldingsPage(portfolioId);
  return (
    <Stack>
      <>{`Asset Allocation and ETFs`}</>
      <div>&nbsp;</div>
      <div>&nbsp;</div>
      <AllocationSunburst items={items} />
      {page.loading && <Text>Loading holdings…</Text>}
      {page.error && <Text>Unable to load holdings.</Text>}
      <Table.Root size="sm">
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader>Weight(%)</Table.ColumnHeader>
            <Table.ColumnHeader>ETF Ticker</Table.ColumnHeader>
            <Table.ColumnHeader>ETF Name</Table.ColumnHeader>
            <Table.ColumnHeader>Investment themes</Table.ColumnHeader>
          </Table.Row>
        </Table.Header>
        <Table.Body>
          {(page.data?.nodes ?? []).map((item) => (
            <Table.Row key={item.id}>
              <Table.Cell>{item.weight}</Table.Cell>
              <Table.Cell>
                <Link href={`/etfs/isin/${item.ticker}`}>{item.ticker}</Link>
              </Table.Cell>
              <Table.Cell>{item.name}</Table.Cell>
              <Table.Cell>{item.themes}</Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>
      <HoldingsPageControls page={page} />
    </Stack>
  );
};
