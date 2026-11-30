"use client";

import { FormatNumber, Stack, Table, Tag, Text } from "@chakra-ui/react";
import { useMemo, useState } from "react";
import { PageControls } from "@/shared/page-controls";
import { paginate } from "@/shared/pagination";
import {
  calculateHoldingReturns,
  type HistoricalPrice,
} from "@/shared/portfolio-history";
import type { LazyPortfolioItemType } from "@/shared/types";

export type ReturnTableType = {
  items: LazyPortfolioItemType[];
  pricesByTicker: Record<string, HistoricalPrice[]>;
};

export const ReturnTable = ({ items, pricesByTicker }: ReturnTableType) => {
  const [page, setPage] = useState(1);
  const tableData = useMemo(
    () => buildTableData(items, pricesByTicker),
    [items, pricesByTicker],
  );
  const pageSize = 10;
  const { currentPage, items: pageItems } = paginate(
    tableData.items,
    page,
    pageSize,
  );

  const renderPercentage = (value: number | null) => {
    if (value === null) return <Text>—</Text>;

    return (
      <Tag.Root
        size="md"
        variant={"subtle"}
        colorPalette={value > 0 ? "green" : "orange"}
      >
        <Tag.Label>
          <FormatNumber
            value={value}
            style="percent"
            maximumFractionDigits={2}
            minimumFractionDigits={2}
          />
        </Tag.Label>
      </Tag.Root>
    );
  };

  return (
    <Stack>
      <Table.Root size="sm">
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader></Table.ColumnHeader>
            <Table.ColumnHeader>YTD</Table.ColumnHeader>
            <Table.ColumnHeader>1M</Table.ColumnHeader>
            <Table.ColumnHeader>6M</Table.ColumnHeader>
            <Table.ColumnHeader>1Y</Table.ColumnHeader>
            <Table.ColumnHeader>5Y</Table.ColumnHeader>
          </Table.Row>
        </Table.Header>
        <Table.Body>
          {pageItems.map((item) => (
            <Table.Row key={item.id}>
              <Table.Cell>{`${item.name} [${item.ticker}]`}</Table.Cell>
              <Table.Cell>{renderPercentage(item.ytd)}</Table.Cell>
              <Table.Cell>{renderPercentage(item["1m"])}</Table.Cell>
              <Table.Cell>{renderPercentage(item["6m"])}</Table.Cell>
              <Table.Cell>{renderPercentage(item["1y"])}</Table.Cell>
              <Table.Cell>{renderPercentage(item["5y"])}</Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>
      <PageControls
        count={tableData.items.length}
        page={currentPage}
        pageSize={pageSize}
        onPageChange={setPage}
      />
    </Stack>
  );
};

function buildTableData(
  items: LazyPortfolioItemType[],
  pricesByTicker: Record<string, HistoricalPrice[]>,
) {
  const returns = calculateHoldingReturns(items, pricesByTicker);
  const returnsByTicker = new Map(
    returns.map((itemReturn) => [itemReturn.ticker, itemReturn]),
  );

  return {
    items: items.map((item) => ({
      ...item,
      ytd: returnsByTicker.get(item.ticker)?.ytd ?? null,
      "1m": returnsByTicker.get(item.ticker)?.["1m"] ?? null,
      "6m": returnsByTicker.get(item.ticker)?.["6m"] ?? null,
      "1y": returnsByTicker.get(item.ticker)?.["1y"] ?? null,
      "5y": returnsByTicker.get(item.ticker)?.["5y"] ?? null,
    })),
  };
}
