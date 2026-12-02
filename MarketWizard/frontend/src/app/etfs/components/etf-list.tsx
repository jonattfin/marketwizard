"use client";

import { EtfThemeType } from "@/shared/types";
import { Breadcrumb, Button, Card, Grid, HStack, Image, Input, Text } from "@chakra-ui/react";
import Link from "next/link";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import Loading from "@/shared/loading";
import { getEtfs } from "@/shared/graphql";
import { useState } from "react";

export function EtfList() {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const [search, setSearch] = useState("");
  const pageSize = 10;
  const { isPending, isPlaceholderData, error, data } = useQuery({
    queryKey: ["etf-themes", search, cursors[cursors.length - 1]],
    queryFn: () => getEtfs(pageSize, cursors[cursors.length - 1], search),
    placeholderData: keepPreviousData,
  });

  if (isPending) return <Loading />;
  if (error || !data)
    return <Text color="red.500">Unable to load ETF themes.</Text>;

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>ETFs</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Text mt="4" fontSize="2xl" fontWeight="bold">
        Discover ETFs by theme
      </Text>
      <Input
        my="4"
        aria-label="Search ETF themes"
        placeholder="Search themes"
        value={search}
        onChange={(event) => {
          setSearch(event.target.value);
          setCursors([null]);
        }}
      />
      <Text mb="4">{data.totalCount} themes found</Text>
      {data.totalCount === 0 && <Text>No themes match your search.</Text>}
      <Grid
        templateColumns={{
          base: "1fr",
          md: "repeat(2, 1fr)",
          lg: "repeat(3, 1fr)",
        }}
        gap="6"
      >
        {data.nodes.map((etf) => (
          <div key={etf.id}>
            <EtfCard etf={etf} />
          </div>
        ))}
      </Grid>
      <br />
      <HStack justify="center" aria-label="ETF themes pagination">
        <Button disabled={isPlaceholderData || cursors.length === 1} onClick={() => setCursors((previous) => previous.slice(0, -1))}>Previous</Button>
        <Button disabled={isPlaceholderData || !data.pageInfo.hasNextPage || !data.pageInfo.endCursor} onClick={() => {
          if (data.pageInfo.endCursor) setCursors((previous) => [...previous, data.pageInfo.endCursor]);
        }}>Next</Button>
      </HStack>
    </>
  );
}

type EtfCardType = {
  readonly etf: EtfThemeType;
};

function EtfCard({ etf }: EtfCardType) {
  return (
    <Link href={`/etfs/theme/${encodeURIComponent(etf.theme)}`}>
      <Card.Root overflow="hidden" variant={"subtle"}>
        <Image src={`${etf.imageUrl}`} height={250} alt=""></Image>
        <Card.Body gap="2">
          <Card.Title data-testid={etf.id}>{etf.name}</Card.Title>
        </Card.Body>
      </Card.Root>
    </Link>
  );
}
