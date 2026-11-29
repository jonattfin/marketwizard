"use client";

import { Icon, Table } from "@chakra-ui/react";
import Loading from "@/shared/loading";
import { getTopNews } from "@/shared/graphql";
import { TopNewsDataType } from "@/shared/types";
import { useQuery } from "@tanstack/react-query";
import { useContext } from "react";
import { CountryContext } from "@/shared/context/country-context";
import { Tooltip } from "@/components/ui/tooltip";
import { LuInfo } from "react-icons/lu";
import { lastUpdatedAt } from "@/shared/helpers";
import { CountryBadge } from "@/shared/country-badge";
import {
  DashboardPagination,
  dashboardPageSize,
  useDashboardPagination,
} from "./table-pagination";

const useTopNews = () => {
  const countries = useContext(CountryContext);

  return useQuery<TopNewsDataType>({
    queryKey: ["top-news", countries],
    queryFn: () => getTopNews(countries),
  });
};

const News = () => {
  const { isPending, error, data } = useTopNews();
  const pagination = useDashboardPagination(data?.items ?? []);

  if (isPending) return <Loading />;
  if (error) return `Page ${error}`;

  return (
    <>
      <Table.Root size={"sm"}>
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader>Headline</Table.ColumnHeader>
            <Table.ColumnHeader>Source</Table.ColumnHeader>
            {/*<Table.ColumnHeader textAlign="end">More info</Table.ColumnHeader>*/}
          </Table.Row>
        </Table.Header>
        <Table.Body>
          {pagination.items.map((item, index) => (
            <Table.Row key={`${item.country}:${item.id}`}>
              <Table.Cell>
                {`${(pagination.currentPage - 1) * dashboardPageSize + index + 1}. ${item.text}`}{" "}
                <CountryBadge country={item.country} />{" "}
                <Tooltip content={item.description}>
                  <Icon fontSize="sm">
                    <LuInfo />
                  </Icon>
                </Tooltip>
              </Table.Cell>
              <Table.Cell>{item.source}</Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>
      {lastUpdatedAt(data?.date)}
      <DashboardPagination {...pagination} />
    </>
  );
};

export default News;
