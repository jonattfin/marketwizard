"use client";

import { Breadcrumb, Flex, Group, Table, Text } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import { AddToPortfolioButton } from "@/app/etfs/isin/[isin]/components/add-to-portfolio-button";
import { AddToWatchlistButton } from "@/app/etfs/isin/[isin]/components/add-to-watchlist-button";
import { getEtfById } from "@/shared/graphql";
import Loading from "@/shared/loading";

export const EtfDetails = ({
  isin,
  theme,
}: Readonly<{ isin: string; theme?: string }>) => {
  const validIdentity = Boolean(
    theme && /^[1-9]\d*$/.test(isin) && Number.isSafeInteger(Number(isin)),
  );
  const catalog = useQuery({
    queryKey: ["etf", theme],
    queryFn: () => getEtfById(theme ?? ""),
    enabled: validIdentity,
  });

  if (!validIdentity)
    return <Text>Select an ETF from a theme to view its details.</Text>;
  if (catalog.isPending) return <Loading />;
  if (catalog.error)
    return <Text color="red.500">Unable to load ETF details.</Text>;

  const fund = catalog.data?.items.find((item) => item.isin === Number(isin));
  if (!fund) return <Text>ETF not found in this theme.</Text>;

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/etfs">ETFs</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>{fund.name}</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Flex justify="flex-end" my="4">
        <Group>
          <AddToWatchlistButton isin={isin} theme={theme} />
          <AddToPortfolioButton isin={isin} theme={theme} />
        </Group>
      </Flex>
      <Table.Root size="sm">
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader>TER</Table.ColumnHeader>
            <Table.ColumnHeader>Distribution policy</Table.ColumnHeader>
            <Table.ColumnHeader>Replication</Table.ColumnHeader>
            <Table.ColumnHeader>Fund size</Table.ColumnHeader>
            <Table.ColumnHeader>Fund domicile</Table.ColumnHeader>
          </Table.Row>
        </Table.Header>
        <Table.Body>
          <Table.Row>
            <Table.Cell>{fund.ter}</Table.Cell>
            <Table.Cell>{fund.useOfProfits}</Table.Cell>
            <Table.Cell>{fund.replicationMethod}</Table.Cell>
            <Table.Cell>{fund.fundSize}</Table.Cell>
            <Table.Cell>{fund.fundDomicile}</Table.Cell>
          </Table.Row>
        </Table.Body>
      </Table.Root>
    </>
  );
};
