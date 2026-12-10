"use client";

import { Box, Icon, Table, Text } from "@chakra-ui/react";
import Loading from "@/shared/loading";
import { TopNewsDataType } from "@/shared/types";
import { useContext } from "react";
import { CountryContext } from "@/shared/context/country-context";
import { Tooltip } from "@/components/ui/tooltip";
import { LuInfo } from "react-icons/lu";
import { lastUpdatedAt } from "@/shared/helpers";
import { CountryBadge } from "@/shared/country-badge";
import {
  DashboardCursorControls,
  DashboardCursorError,
  dashboardPageSize,
  useDashboardCursor,
} from "./table-pagination";

const useTopNews = () => {
  const countries = useContext(CountryContext);

  return useDashboardCursor<TopNewsDataType["items"][number]>(
    "topNews",
    countries,
  );
};

const News = () => {
  const pagination = useTopNews();
  const { isPending, error, data } = pagination;

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load news. Please try again later."
      />
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh news; showing the last available data.
        </Text>
      )}
      <Box overflowX="auto">
        <Table.Root size={"sm"}>
          <Table.Header>
            <Table.Row>
              <Table.ColumnHeader>Headline</Table.ColumnHeader>
              <Table.ColumnHeader>Source</Table.ColumnHeader>
              {/*<Table.ColumnHeader textAlign="end">More info</Table.ColumnHeader>*/}
            </Table.Row>
          </Table.Header>
          <Table.Body>
            {(data?.nodes ?? []).map((item, index) => (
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
      </Box>
      {lastUpdatedAt(data?.date)}
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};

export default News;
