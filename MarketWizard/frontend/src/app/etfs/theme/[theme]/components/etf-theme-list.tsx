"use client";

import {
  Breadcrumb,
  Grid,
  GridItem,
  Image,
  Input,
  Table,
  Text,
} from "@chakra-ui/react";

import Link from "next/link";
import { useQuery } from "@tanstack/react-query";
import type { EtfThemeByIdType } from "@/shared/types";
import Loading from "@/shared/loading";
import { getEtfById } from "@/shared/graphql";
import { useState } from "react";
import { paginate } from "@/shared/pagination";
import { PageControls } from "@/shared/page-controls";
import { filterFunds } from "@/app/etfs/discovery";

export type EtfThemeListProps = {
  theme: string;
};

const useEtfTheme = (theme: string) => {
  const { isPending, error, data } = useQuery<EtfThemeByIdType | null>({
    queryKey: ["etf", theme],
    queryFn: () => getEtfById(theme),
  });

  return { isPending, error, data: data };
};

export default function EtfThemeList({ theme }: Readonly<EtfThemeListProps>) {
  const { isPending, error, data: etf } = useEtfTheme(theme);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");

  if (isPending) return <Loading />;
  if (error) return <Text color="red.500">Unable to load ETF theme.</Text>;
  if (!etf) return <Text>ETF theme not found.</Text>;

  const pageSize = 10;
  const filtered = filterFunds(etf.items, search);
  const { currentPage, items } = paginate(filtered, page, pageSize);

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
          setPage(1);
        }}
      />
      <Text mb="4">{filtered.length} funds found</Text>
      {filtered.length === 0 && (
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
          {items.map((item) => (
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

      <PageControls count={filtered.length} pageSize={pageSize} page={currentPage} onPageChange={setPage} />
    </>
  );
}
