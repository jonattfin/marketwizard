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
  PortfoliosDocument,
  RemovePortfolioPurchaseDocument,
  SessionDocument,
  UpdatePortfolioDocument,
} from "@/gql/generated";
import Loading from "@/shared/loading";

const PortfoliosPage = () => {
  const [name, setName] = useState("");
  const [portfolioNames, setPortfolioNames] = useState<Record<string, string>>(
    {},
  );
  const session = useQuery(SessionDocument);
  const authenticated = session.data?.session.authenticated === true;
  const portfolios = useQuery(PortfoliosDocument, {
    skip: !authenticated,
  });
  const refetchOptions = {
    refetchQueries: [PortfoliosDocument],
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
  const portfolioList = portfolios.data?.portfolios ?? [];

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
              {portfolio.purchases.length ? (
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
                    {portfolio.purchases.map((purchase) => (
                      <Table.Row key={purchase.id}>
                        <Table.Cell>
                          {purchase.name} ({purchase.isin})
                        </Table.Cell>
                        <Table.Cell>{purchase.themeId}</Table.Cell>
                        <Table.Cell>
                          {purchase.pricePerShare.toFixed(2)}
                        </Table.Cell>
                        <Table.Cell>
                          {purchase.shares
                            .toFixed(6)
                            .replace(/0+$/, "")
                            .replace(/\.$/, "")}
                        </Table.Cell>
                        <Table.Cell>
                          {(purchase.pricePerShare * purchase.shares).toFixed(
                            2,
                          )}
                        </Table.Cell>
                        <Table.Cell>
                          <Button
                            size="sm"
                            variant="outline"
                            disabled={removeState.loading}
                            onClick={() =>
                              void removePurchase({
                                variables: {
                                  portfolioId: portfolio.id,
                                  purchaseId: purchase.id,
                                },
                              }).catch(() => {})
                            }
                          >
                            Remove
                          </Button>
                        </Table.Cell>
                      </Table.Row>
                    ))}
                  </Table.Body>
                </Table.Root>
              ) : (
                <Text>
                  No ETF purchases yet. Add one from an ETF details page.
                </Text>
              )}
            </Stack>
          );
        })
      ) : (
        <Text>
          Create your first portfolio to start tracking ETF purchases.
        </Text>
      )}
    </Stack>
  );
};

export default PortfoliosPage;
