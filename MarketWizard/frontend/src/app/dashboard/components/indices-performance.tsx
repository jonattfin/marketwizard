"use client";

import { useQuery } from "@apollo/client/react";
import { Grid, GridItem, Text } from "@chakra-ui/react";
import React, { Suspense, useContext } from "react";
import { IndicesDocument } from "@/gql/generated";
import { CountryContext } from "@/shared/context/country-context";
import { IndicesTable } from "@/shared/indices-table";
import Loading from "@/shared/loading";

const WorldMap = React.lazy(
  () => import("@/app/dashboard/components/world-map"),
);

export const useIndicesPerformance = () => {
  const query = useQuery(IndicesDocument);
  return {
    ...query,
    isPending: query.loading,
    data: query.data?.indices,
  };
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
        <IndicesTable {...{ countries, onCountryChanged }}></IndicesTable>
      </GridItem>
    </Grid>
  );
};

export default IndicesPerformance;
