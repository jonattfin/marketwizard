"use client";

import { useQuery } from "@apollo/client/react";
import { Breadcrumb, Flex, Grid, Group, Heading, Text } from "@chakra-ui/react";
import { AddToPortfolioButton } from "@/app/etfs/isin/[isin]/components/add-to-portfolio-button";
import { AddToWatchlistButton } from "@/app/etfs/isin/[isin]/components/add-to-watchlist-button";
import { EtfByIdDocument } from "@/gql/generated";
import Loading from "@/shared/loading";

export const EtfDetails = ({
  isin,
  theme,
}: Readonly<{ isin: string; theme?: string }>) => {
  const validIdentity = Boolean(
    theme && /^[1-9]\d*$/.test(isin) && Number.isSafeInteger(Number(isin)),
  );
  const catalog = useQuery(EtfByIdDocument, {
    variables: { id: theme ?? "" },
    skip: !validIdentity,
  });

  if (!validIdentity)
    return <Text>Select an ETF from a theme to view its details.</Text>;
  if (catalog.loading) return <Loading />;
  if (catalog.error)
    return <Text color="red.500">Unable to load ETF details.</Text>;

  const fund = catalog.data?.etfById?.items.find(
    (item) => item.isin === Number(isin),
  );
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
            <Breadcrumb.Link
              href={`/etfs/theme/${encodeURIComponent(theme ?? "")}`}
            >
              {catalog.data?.etfById?.name ?? "Theme"}
            </Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>{fund.name}</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Heading mt="6">{fund.name}</Heading>
      <Text mt="2">Catalog ID: {fund.isin}</Text>
      <Flex justify="flex-end" my="4">
        <Group>
          <AddToWatchlistButton isin={isin} theme={theme} />
          <AddToPortfolioButton isin={isin} theme={theme} />
        </Group>
      </Flex>
      <Heading size="md" mb="4">
        Fund details
      </Heading>
      <Grid
        as="dl"
        templateColumns={{ base: "1fr", md: "repeat(2, 1fr)" }}
        gap="4"
      >
        {[
          ["TER", fund.ter],
          ["Distribution policy", fund.useOfProfits],
          ["Replication", fund.replicationMethod],
          ["Fund size", fund.fundSize],
          ["Fund domicile", fund.fundDomicile],
        ].map(([label, value]) => (
          <div key={label}>
            <Text as="dt" fontWeight="bold">
              {label}
            </Text>
            <Text as="dd">{value ?? "Not available"}</Text>
          </div>
        ))}
      </Grid>
      <Text mt="6">
        Holdings, listings and performance are not available in the catalog.
      </Text>
    </>
  );
};
