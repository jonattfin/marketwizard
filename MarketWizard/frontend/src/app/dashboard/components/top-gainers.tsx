"use client";

import { FormatNumber, Table, Tag, Text } from "@chakra-ui/react";
import { useContext } from "react";
import { CountryContext } from "@/shared/context/country-context";
import { CountryBadge } from "@/shared/country-badge";
import { lastUpdatedAt } from "@/shared/helpers";
import Loading from "@/shared/loading";
import type { SectorType } from "@/shared/types";
import {
  DashboardCursorControls,
  DashboardCursorError,
  useDashboardCursor,
} from "./table-pagination";

const useGainers = (period: number) => {
  const countries = useContext(CountryContext);

  return useDashboardCursor<{
    type: SectorType;
    change: number;
    country: string;
  }>("topGainers", countries, String(period));
};

const useLosers = (period: number) => {
  const countries = useContext(CountryContext);

  return useDashboardCursor<{
    type: SectorType;
    change: number;
    country: string;
  }>("topLosers", countries, String(period));
};

const useTopIndustries = (period: number) => {
  const countries = useContext(CountryContext);

  return useDashboardCursor<{
    type: SectorType;
    change: number;
    country: string;
  }>("topIndustries", countries, String(period));
};

const useWorstIndustries = (period: number) => {
  const countries = useContext(CountryContext);

  return useDashboardCursor<{
    type: SectorType;
    change: number;
    country: string;
  }>("worstIndustries", countries, String(period));
};

export const TopGainers = ({ period }: { period: number }) => {
  const pagination = useGainers(period);
  const { isPending, error, data } = pagination;

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load market performance. Please try again later."
      />
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent items={data?.nodes} date={data?.date} />
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};

export const TopLosers = ({ period }: { period: number }) => {
  const pagination = useLosers(period);
  const { isPending, error, data } = pagination;

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load market performance. Please try again later."
      />
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent items={data?.nodes} date={data?.date} />
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};

export const TopIndustries = ({ period }: { period: number }) => {
  const pagination = useTopIndustries(period);
  const { isPending, error, data } = pagination;

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load market performance. Please try again later."
      />
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent items={data?.nodes} date={data?.date} />
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};

export const WorstIndusties = ({ period }: { period: number }) => {
  const pagination = useWorstIndustries(period);
  const { isPending, error, data } = pagination;

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load market performance. Please try again later."
      />
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent items={data?.nodes} date={data?.date} />
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};

type SharedType = {
  items?: { type: SectorType; change: number; country: string }[];
  date?: Date | string | null;
};

const SharedComponent = ({ items, date }: SharedType) => {
  return (
    <>
      <Table.Root size="sm" interactive>
        <Table.Body>
          {(items ?? []).map((item) => (
            <Table.Row key={`${item.country}:${item.type}`}>
              <Table.Cell>
                <div>
                  {item.type}
                  <CountryBadge country={item.country} />
                </div>
              </Table.Cell>
              <Table.Cell textAlign="end">
                <Tag.Root
                  size="md"
                  variant={"subtle"}
                  colorPalette={item.change > 0 ? "green" : "orange"}
                >
                  <Tag.Label>
                    <FormatNumber
                      value={item.change}
                      style="percent"
                      maximumFractionDigits={2}
                      minimumFractionDigits={2}
                    />
                  </Tag.Label>
                </Tag.Root>
              </Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>
      {lastUpdatedAt(date)}
    </>
  );
};
