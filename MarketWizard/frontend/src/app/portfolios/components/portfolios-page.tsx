"use client";

import { useMutation, useQuery } from "@apollo/client/react";
import {
  Breadcrumb,
  Button,
  Flex,
  Heading,
  Input,
  Stack,
  Table,
  Text,
} from "@chakra-ui/react";
import Link from "next/link";
import { useState } from "react";
import { toaster } from "@/components/ui/toaster";
import {
  CreatePortfolioDocument,
  DeletePortfolioDocument,
  PersonalOverviewSummaryDocument,
  PortfolioConnectionDocument,
  PortfolioPurchasesDocument,
  RemovePortfolioPurchaseDocument,
  SessionDocument,
  UpdatePortfolioDocument,
} from "@/gql/generated";
import Loading from "@/shared/loading";

const ETF_THEMES: Record<number, string> = {
  1: "SP500-ETFs",
  2: "Nasdaq-100-ETFs",
  3: "MSCI-World-ETFs",
  4: "Defense-ETFs",
  5: "AI-ETFs",
};

const getEtfTheme = (themeId: number) => ETF_THEMES[themeId] ?? "";

const PortfoliosPage = () => {
  const [name, setName] = useState("");
  const [portfolioNames, setPortfolioNames] = useState<Record<string, string>>(
    {},
  );
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const after = cursors[cursors.length - 1];
  const session = useQuery(SessionDocument);
  const authenticated = session.data?.session.authenticated === true;
  const portfolios = useQuery(PortfolioConnectionDocument, {
    variables: { first: 10, after },
    skip: !authenticated,
  });
  const refetchOptions = {
    refetchQueries: [
      PortfolioConnectionDocument,
      PortfolioPurchasesDocument,
      PersonalOverviewSummaryDocument,
    ],
    awaitRefetchQueries: true,
    onError: (error: Error) =>
      toaster.create({ title: error.message, type: "error" as const }),
  };
  const [createPortfolio, createState] = useMutation(CreatePortfolioDocument, {
    ...refetchOptions,
    onCompleted: () => {
      setName("");
      toaster.create({ title: "Portfolio created.", type: "success" });
    },
  });
  const [updatePortfolio, updateState] = useMutation(UpdatePortfolioDocument, {
    ...refetchOptions,
    onCompleted: () => {
      toaster.create({ title: "Portfolio updated.", type: "success" });
    },
  });
  const [deletePortfolio, deleteState] = useMutation(
    DeletePortfolioDocument,
    refetchOptions,
  );
  const [removePurchase, removeState] = useMutation(
    RemovePortfolioPurchaseDocument,
    refetchOptions,
  );

  if (session.loading) return <Loading />;
  if (session.error)
    return <Text color="red.500">{session.error.message}</Text>;
  if (!authenticated) {
    return (
      <Stack gap="4" py="8">
        <Text>Sign in to create and view your portfolios.</Text>
        <Button asChild alignSelf="flex-start">
          <Link href="/account?returnTo=%2Fportfolios">Sign in</Link>
        </Button>
      </Stack>
    );
  }
  if (portfolios.loading && !portfolios.data) return <Loading />;
  if (portfolios.error)
    return <Text color="red.500">{portfolios.error.message}</Text>;
  const portfolioPage = portfolios.data?.portfolioConnection;
  const portfolioList = portfolioPage?.nodes ?? [];

  return (
    <Stack gap="5">
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>My Portfolios</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Heading size="lg">My Portfolios</Heading>
      <Stack direction="row" maxW="md">
        <Input
          aria-label="Portfolio name"
          placeholder="Portfolio name"
          maxLength={100}
          value={name}
          onChange={(event) => setName(event.target.value)}
        />
        <Button
          disabled={!name.trim() || createState.loading}
          onClick={() =>
            void createPortfolio({ variables: { name: name.trim() } }).catch(
              () => {},
            )
          }
        >
          Create portfolio
        </Button>
      </Stack>
      {portfolioList.length ? (
        portfolioList.map((portfolio) => {
          const portfolioName = portfolioNames[portfolio.id] ?? portfolio.name;
          return (
            <Stack
              key={portfolio.id}
              gap="4"
              borderWidth="1px"
              borderRadius="md"
              p="4"
            >
              <Flex gap="2" wrap="wrap">
                <Input
                  aria-label={`Portfolio name ${portfolio.name}`}
                  maxLength={100}
                  value={portfolioName}
                  onChange={(event) =>
                    setPortfolioNames((current) => ({
                      ...current,
                      [portfolio.id]: event.target.value,
                    }))
                  }
                />
                <Button
                  disabled={!portfolioName.trim() || updateState.loading}
                  onClick={() =>
                    void updatePortfolio({
                      variables: {
                        id: portfolio.id,
                        name: portfolioName.trim(),
                      },
                    }).catch(() => {})
                  }
                >
                  Save name
                </Button>
                <Button
                  variant="outline"
                  disabled={deleteState.loading}
                  onClick={() =>
                    void deletePortfolio({
                      variables: { id: portfolio.id },
                    }).catch(() => {})
                  }
                >
                  Delete portfolio
                </Button>
              </Flex>
              <PortfolioPurchaseList
                portfolioId={portfolio.id}
                removing={removeState.loading}
                onRemove={async (purchaseId) => {
                  await removePurchase({
                    variables: { portfolioId: portfolio.id, purchaseId },
                  });
                }}
              />
            </Stack>
          );
        })
      ) : (
        <Text>
          Create your first portfolio to start tracking ETF purchases.
        </Text>
      )}
      {portfolioPage && (cursors.length > 1 || portfolioPage.pageInfo.hasNextPage) && (
        <Stack direction="row" justify="center" aria-label="Portfolio pagination">
          <Button
            disabled={cursors.length === 1 || portfolios.loading}
            onClick={() => setCursors((pages) => pages.slice(0, -1))}
          >
            Previous
          </Button>
          <Text>
            Page {cursors.length} · {portfolioPage.totalCount} portfolios
          </Text>
          <Button
            disabled={
              !portfolioPage.pageInfo.hasNextPage ||
              !portfolioPage.pageInfo.endCursor ||
              portfolios.loading
            }
            onClick={() => {
              const cursor = portfolioPage.pageInfo.endCursor;
              if (cursor) setCursors((pages) => [...pages, cursor]);
            }}
          >
            Next
          </Button>
        </Stack>
      )}
    </Stack>
  );
};

function PortfolioPurchaseList({
  portfolioId,
  removing,
  onRemove,
}: {
  portfolioId: string;
  removing: boolean;
  onRemove: (purchaseId: string) => Promise<void>;
}) {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const after = cursors[cursors.length - 1];
  const query = useQuery(PortfolioPurchasesDocument, {
    variables: { id: portfolioId, first: 10, after },
  });
  const connection = query.data?.portfolio?.purchasesConnection;
  const stockConnection =
    query.data?.portfolio?.stockPurchasesConnection;

  if (query.loading && !connection) return <Text>Loading purchases...</Text>;
  if (query.error)
    return <Text color="red.500">{query.error.message}</Text>;
  if (!connection) return <Text>Unable to load portfolio purchases.</Text>;
  const totalCount =
    connection.totalCount + (stockConnection?.totalCount ?? 0);
  if (totalCount === 0)
    return <Text>No purchases yet. Add assets from their detail pages.</Text>;

  return (
    <>
      <Table.Root size="sm">
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader>ETF</Table.ColumnHeader>
            <Table.ColumnHeader>Theme ID</Table.ColumnHeader>
            <Table.ColumnHeader>Price per share</Table.ColumnHeader>
            <Table.ColumnHeader>Shares</Table.ColumnHeader>
            <Table.ColumnHeader>Purchase value</Table.ColumnHeader>
            <Table.ColumnHeader>Action</Table.ColumnHeader>
          </Table.Row>
        </Table.Header>
        <Table.Body>
          {(connection.nodes ?? []).map((purchase) => (
            <Table.Row key={purchase.id}>
              <Table.Cell>
                <Link
                  href={`/etfs/isin/${purchase.isin}?theme=${encodeURIComponent(getEtfTheme(purchase.themeId))}`}
                >
                  {purchase.name} ({purchase.isin})
                </Link>
              </Table.Cell>
              <Table.Cell>{purchase.themeId}</Table.Cell>
              <Table.Cell>{purchase.pricePerShare.toFixed(2)}</Table.Cell>
              <Table.Cell>
                {purchase.shares
                  .toFixed(6)
                  .replace(/0+$/, "")
                  .replace(/\.$/, "")}
              </Table.Cell>
              <Table.Cell>
                {(purchase.pricePerShare * purchase.shares).toFixed(2)}
              </Table.Cell>
              <Table.Cell>
                <Button
                  size="sm"
                  variant="outline"
                  disabled={removing}
                  onClick={() => {
                    void onRemove(purchase.id).then(
                      () => setCursors([null]),
                      () => {},
                    );
                  }}
                >
                  Remove
                </Button>
              </Table.Cell>
            </Table.Row>
          ))}
          {(stockConnection?.nodes ?? []).map((purchase) => (
            <Table.Row key={purchase.id}>
              <Table.Cell>
                <Link href={`/stocks/${encodeURIComponent(purchase.symbol)}`}>
                  {purchase.name} ({purchase.symbol})
                </Link>
              </Table.Cell>
              <Table.Cell>-</Table.Cell>
              <Table.Cell>{purchase.pricePerShare.toFixed(2)}</Table.Cell>
              <Table.Cell>
                {purchase.shares
                  .toFixed(6)
                  .replace(/0+$/, "")
                  .replace(/\.$/, "")}
              </Table.Cell>
              <Table.Cell>
                {(purchase.pricePerShare * purchase.shares).toFixed(2)}
              </Table.Cell>
              <Table.Cell>-</Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>
      {(cursors.length > 1 || connection.pageInfo.hasNextPage) && (
        <Stack
          direction="row"
          aria-label="Portfolio purchases pagination"
          mt="3"
        >
          <Button
            size="sm"
            disabled={cursors.length === 1 || query.loading}
            onClick={() => setCursors((pages) => pages.slice(0, -1))}
          >
            Previous
          </Button>
          <Button
            size="sm"
            disabled={
              !connection.pageInfo.hasNextPage ||
              !connection.pageInfo.endCursor ||
              query.loading
            }
            onClick={() => {
              const cursor = connection.pageInfo.endCursor;
              if (cursor) setCursors((pages) => [...pages, cursor]);
            }}
          >
            Next
          </Button>
        </Stack>
      )}
    </>
  );
}

export default PortfoliosPage;
