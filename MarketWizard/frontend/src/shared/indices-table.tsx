"use client";

import { Box, FormatNumber, Switch, Table, Tag, Text } from "@chakra-ui/react";
import { IndicePerformanceDataType } from "@/shared/types";
import { HiCheck, HiX } from "react-icons/hi";
import { lastUpdatedAt } from "@/shared/helpers";
import { CountryBadge } from "@/shared/country-badge";
import {
  DashboardCursorControls,
  DashboardCursorError,
  useDashboardCursor,
} from "@/app/dashboard/components/table-pagination";

export type IndiceTableType = {
  countries: string[];
  onCountryChanged: (countryCode: string, checked: boolean) => void;
};

export const IndicesTable = ({
  countries,
  onCountryChanged,
}: Readonly<IndiceTableType>) => {
  const pagination =
    useDashboardCursor<IndicePerformanceDataType["items"][number]>("indices");
  const { data, isPending, error } = pagination;
  if (isPending) return <Text>Loading indices...</Text>;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load indices. Please try again later."
      />
    );
  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh indices; showing the last available data.
        </Text>
      )}
      <Box overflowX="auto">
        <Table.Root size="sm" interactive>
          <Table.Header>
            <Table.Row>
              <Table.ColumnHeader>Indice</Table.ColumnHeader>
              <Table.ColumnHeader>Chg%</Table.ColumnHeader>
              <Table.ColumnHeader>Points</Table.ColumnHeader>
              <Table.ColumnHeader textAlign="end">Off/On</Table.ColumnHeader>
            </Table.Row>
          </Table.Header>
          <Table.Body>
            {(data?.nodes ?? []).map((item) => (
              <Table.Row key={item.id}>
                <Table.Cell>
                  {item.name}
                  <CountryBadge country={item.countryCode} />
                </Table.Cell>
                <Table.Cell>
                  <Tag.Root
                    size="md"
                    variant={"subtle"}
                    colorPalette={
                      item.regularMarketChangePercent > 0 ? "green" : "orange"
                    }
                  >
                    <Tag.Label>
                      <FormatNumber
                        value={item.regularMarketChangePercent}
                        style="percent"
                        maximumFractionDigits={2}
                        minimumFractionDigits={2}
                      />
                    </Tag.Label>
                  </Tag.Root>
                </Table.Cell>
                <Table.Cell>
                  <FormatNumber value={item.regularMarketPrice} />
                </Table.Cell>
                <Table.Cell textAlign="end">
                  <Switch.Root
                    size={"sm"}
                    variant={"raised"}
                    checked={countries.includes(item.countryCode)}
                    disabled={
                      countries.length === 1 &&
                      countries[0] === item.countryCode
                    }
                    aria-label={`Select ${item.name}`}
                    onCheckedChange={(e) =>
                      onCountryChanged(item.countryCode, e.checked)
                    }
                  >
                    <Switch.HiddenInput />
                    <Switch.Control>
                      <Switch.Thumb>
                        <Switch.ThumbIndicator fallback={<HiX color="black" />}>
                          <HiCheck />
                        </Switch.ThumbIndicator>
                      </Switch.Thumb>
                    </Switch.Control>
                  </Switch.Root>
                </Table.Cell>
              </Table.Row>
            ))}
          </Table.Body>
        </Table.Root>
      </Box>
      {lastUpdatedAt(data?.date)}
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};
