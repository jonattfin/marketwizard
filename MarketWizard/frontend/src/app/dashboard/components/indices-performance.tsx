"use client";

import Loading from "@/shared/loading";
import { getIndices } from "@/shared/graphql";
import { Grid, GridItem, Text } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import { IndicePerformanceDataType } from "@/shared/types";

import React, { Suspense, useContext } from "react";
import { CountryContext } from "@/shared/context/country-context";
import { IndicesTable } from "@/shared/indices-table";

const WorldMap = React.lazy(
  () => import("@/app/dashboard/components/world-map"),
);

export const useIndicesPerformance = () => {
  return useQuery<IndicePerformanceDataType>({
    queryKey: ["indices"],
    queryFn: getIndices,
  });
};

type IndicesPerformanceType = {
  onCountryChanged: (countryCode: string, checked: boolean) => void;
};

const IndicesPerformance = ({ onCountryChanged }: IndicesPerformanceType) => {
  const { isPending, error, data } = useIndicesPerformance();
  const countries = useContext(CountryContext);

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <Text role="alert">Unable to load indices. Please try again later.</Text>
    );

  const selectedIndices = data?.items
    ?.filter((item) => countries.includes(item.countryCode))
    .map((item) => {
      return { id: item.countryCode, value: item.regularMarketPrice };
    });

  return (
    <Grid
      templateColumns={{
        base: "1fr",
        md: "repeat(1, 1fr)",
        lg: "repeat(4, 1fr)",
      }}
      gap="6"
    >
      <GridItem colSpan={{ base: 1, lg: 3 }} minW={0}>
        <Suspense fallback={<Loading />}>
          <WorldMap data={selectedIndices}></WorldMap>
        </Suspense>
      </GridItem>
      <GridItem>
        <Text fontSize="sm" color="fg.muted">
          Market data source and price delay are not provided. Check the update
          time before relying on these figures.
        </Text>
        {error && (
          <Text role="status">
            Could not refresh indices; showing the last available data.
          </Text>
        )}
        <IndicesTable {...{ data, countries, onCountryChanged }}></IndicesTable>
      </GridItem>
    </Grid>
  );
};

export default IndicesPerformance;
