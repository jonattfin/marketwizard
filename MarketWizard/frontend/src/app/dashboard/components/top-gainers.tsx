"use client";

import Loading from "@/shared/loading";
import {
  getTopGainers,
  getTopLosers,
  getTopIndustries,
  getWorstIndustries,
} from "@/shared/graphql";
import { FormatNumber, Table, Tag, Text } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import {
  GainersDataType,
  LosersDataType,
  SectorType,
  TopIndustriesDataType,
  WorstIndustriesDataType,
} from "@/shared/types";
import { useContext } from "react";
import { CountryContext } from "@/shared/context/country-context";
import { lastUpdatedAt } from "@/shared/helpers";
import { CountryBadge } from "@/shared/country-badge";
import {
  DashboardPagination,
  useDashboardPagination,
} from "./table-pagination";

const useGainers = (period: number) => {
  const countries = useContext(CountryContext);

  return useQuery<GainersDataType>({
    queryKey: ["top-gainers", period, countries],
    queryFn: () => getTopGainers(countries, String(period)),
  });
};

const useLosers = (period: number) => {
  const countries = useContext(CountryContext);

  return useQuery<LosersDataType>({
    queryKey: ["top-losers", period, countries],
    queryFn: () => getTopLosers(countries, String(period)),
  });
};

const useTopIndustries = (period: number) => {
  const countries = useContext(CountryContext);

  const { isPending, error, data } = useQuery<TopIndustriesDataType>({
    queryKey: ["top-industries", period, countries],
    queryFn: () => getTopIndustries(countries, String(period)),
  });

  return {
    isPending,
    error,
    data: data,
  };
};

const useWorstIndustries = (period: number) => {
  const countries = useContext(CountryContext);

  const { isPending, error, data } = useQuery<WorstIndustriesDataType>({
    queryKey: ["worst-industries", period, countries],
    queryFn: () => getWorstIndustries(countries, String(period)),
  });

  return {
    isPending,
    error,
    data: data,
  };
};

export const TopGainers = ({ period }: { period: number }) => {
  const { isPending, error, data } = useGainers(period);

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <Text role="alert">
        Unable to load market performance. Please try again later.
      </Text>
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent {...data} />
    </>
  );
};

export const TopLosers = ({ period }: { period: number }) => {
  const { isPending, error, data } = useLosers(period);

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <Text role="alert">
        Unable to load market performance. Please try again later.
      </Text>
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent {...data} />
    </>
  );
};

export const TopIndustries = ({ period }: { period: number }) => {
  const { isPending, error, data } = useTopIndustries(period);

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <Text role="alert">
        Unable to load market performance. Please try again later.
      </Text>
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent {...data} />
    </>
  );
};

export const WorstIndusties = ({ period }: { period: number }) => {
  const { isPending, error, data } = useWorstIndustries(period);

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <Text role="alert">
        Unable to load market performance. Please try again later.
      </Text>
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh market performance; showing the last available data.
        </Text>
      )}
      <SharedComponent {...data} />
    </>
  );
};

type SharedType = {
  items?: { type: SectorType; change: number; country: string }[];
  date?: Date;
};

const SharedComponent = ({ items, date }: SharedType) => {
  const pagination = useDashboardPagination(items ?? []);
  return (
    <>
      <Table.Root size="sm" interactive>
        <Table.Body>
          {pagination.items.map((item) => (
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
      <DashboardPagination {...pagination} />
    </>
  );
};
