"use client";

import { useQuery } from "@apollo/client/react";
import {
  Breadcrumb,
  Button,
  Card,
  Grid,
  HStack,
  Image,
  Input,
  Text,
} from "@chakra-ui/react";
import Link from "next/link";
import { useState } from "react";
import { EtfsDocument } from "@/gql/generated";
import Loading from "@/shared/loading";
import type { EtfThemeType } from "@/shared/types";

export function EtfList() {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const [search, setSearch] = useState("");
  const pageSize = 10;
  const query = useQuery(EtfsDocument, {
    variables: { first: pageSize, after: cursors[cursors.length - 1], search },
  });
  const { loading, error } = query;
  const data = query.data?.etfThemes;

  if (loading && !data) return <Loading />;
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
        {(data.nodes ?? []).map((etf) => (
          <div key={etf.id}>
            <EtfCard
              etf={{
                id: etf.id,
                name: etf.name,
                theme: etf.theme,
                description: etf.description ?? undefined,
                imageUrl: etf.imageUrl ?? undefined,
              }}
            />
          </div>
        ))}
      </Grid>
      <br />
      <HStack justify="center" aria-label="ETF themes pagination">
        <Button
          disabled={loading || cursors.length === 1}
          onClick={() => setCursors((previous) => previous.slice(0, -1))}
        >
          Previous
        </Button>
        <Button
          disabled={
            loading || !data.pageInfo.hasNextPage || !data.pageInfo.endCursor
          }
          onClick={() => {
            const cursor = data.pageInfo.endCursor;
            if (cursor) setCursors((previous) => [...previous, cursor]);
          }}
        >
          Next
        </Button>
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
