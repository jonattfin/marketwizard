"use client";

import {
  Breadcrumb,
  Button,
  Grid,
  GridItem,
  HStack,
  Image,
  Input,
  Table,
  Text,
} from "@chakra-ui/react";

import Link from "next/link";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import Loading from "@/shared/loading";
import { getThemeDetail, getThemeFunds } from "../funds-graphql";
import { useState } from "react";

export type EtfThemeListProps = {
  theme: string;
};

export default function EtfThemeList({ theme }: Readonly<EtfThemeListProps>) {
  return <ThemeDetail key={theme} theme={theme} />;
}

function ThemeDetail({ theme }: Readonly<EtfThemeListProps>) {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const [search, setSearch] = useState("");
  const { isPending, error, data: etf } = useQuery({
    queryKey: ["etf-theme-detail", theme],
    queryFn: () => getThemeDetail(theme),
  });
  const funds = useQuery({
    queryKey: ["etf-theme-funds", theme, search, cursors[cursors.length - 1]],
    queryFn: () => getThemeFunds(theme, 10, cursors[cursors.length - 1], search),
    enabled: !!etf,
    placeholderData: keepPreviousData,
  });

  if (isPending) return <Loading />;
  if (error) return <Text color="red.500">Unable to load ETF theme.</Text>;
  if (!etf) return <Text>ETF theme not found.</Text>;

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Link href="/etfs">ETFs</Breadcrumb.Link>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>{etf?.name}</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <div>&nbsp;</div>

      <Grid
        templateColumns={{
          base: "1fr",
          md: "repeat(1, 1fr)",
          lg: "repeat(3, 1fr)",
        }}
        gap="6"
      >
        <GridItem colSpan={1}>
          <Image rounded="md" src={etf?.imageUrl} alt="" />
        </GridItem>
        <GridItem colSpan={2}>{etf?.description}</GridItem>
        <GridItem colSpan={2}></GridItem>
      </Grid>

      <Input
        my="4"
        aria-label="Search ETFs in this theme"
        placeholder="Search funds by name, identifier or attributes"
        value={search}
        onChange={(event) => {
          setSearch(event.target.value);
          setCursors([null]);
        }}
      />
      {funds.isPending && <Loading />}
      {funds.error && <Text color="red.500">Unable to load ETF funds.</Text>}
      {funds.data && <Text mb="4">{funds.data.totalCount} funds found</Text>}
      {funds.data?.totalCount === 0 && (
        <Text>No funds match your search in this theme.</Text>
      )}
      <Table.Root size="sm">
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader>ETF name / catalog ID</Table.ColumnHeader>
            <Table.ColumnHeader>Fund size</Table.ColumnHeader>
            <Table.ColumnHeader>TER</Table.ColumnHeader>
            <Table.ColumnHeader>Use of profits</Table.ColumnHeader>
            <Table.ColumnHeader>Fund domicile</Table.ColumnHeader>
            <Table.ColumnHeader>Replication method</Table.ColumnHeader>
          </Table.Row>
        </Table.Header>
        <Table.Body>
          {funds.data?.nodes.map((item) => (
            <Table.Row key={item.isin}>
              <Table.Cell>
                <Link
                  href={`/etfs/isin/${item.isin}?theme=${encodeURIComponent(theme)}`}
                >
                  {item.name}
                </Link>
                <Text fontSize="sm">Catalog ID: {item.isin}</Text>
              </Table.Cell>
              <Table.Cell>{item.fundSize}</Table.Cell>
              <Table.Cell>{item.ter}</Table.Cell>
              <Table.Cell>{item.useOfProfits}</Table.Cell>
              <Table.Cell>{item.fundDomicile}</Table.Cell>
              <Table.Cell>{item.replicationMethod}</Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>

      <HStack justify="center" aria-label="ETF funds pagination">
        <Button disabled={funds.isPlaceholderData || cursors.length === 1 || !funds.data} onClick={() => setCursors((previous) => previous.slice(0, -1))}>Previous</Button>
        <Button disabled={funds.isPlaceholderData || !funds.data?.pageInfo.hasNextPage || !funds.data.pageInfo.endCursor} onClick={() => {
          const cursor = funds.data?.pageInfo.endCursor;
          if (cursor) setCursors((previous) => [...previous, cursor]);
        }}>Next</Button>
      </HStack>
    </>
  );
}
