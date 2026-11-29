"use client";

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
import { useMutation, useQuery } from "@tanstack/react-query";
import Link from "next/link";
import { useState } from "react";
import { toaster } from "@/components/ui/toaster";
import {
  createPortfolio as createPortfolioRequest,
  deletePortfolio as deletePortfolioRequest,
  getPortfolios,
  getSession,
  removePortfolioPurchase,
  updatePortfolio as updatePortfolioRequest,
} from "@/shared/graphql";
import Loading from "@/shared/loading";
import { queryClient } from "@/shared/queryClient";

const PortfoliosPage = () => {
  const [name, setName] = useState("");
  const [portfolioNames, setPortfolioNames] = useState<Record<string, string>>(
    {},
  );
  const session = useQuery({ queryKey: ["session"], queryFn: getSession });
  const portfolios = useQuery({
    queryKey: ["portfolios"],
    queryFn: getPortfolios,
    enabled: session.data?.authenticated === true,
  });
  const createPortfolio = useMutation({
    mutationFn: (portfolioName: string) =>
      createPortfolioRequest(portfolioName),
    onSuccess: async () => {
      setName("");
      await queryClient.invalidateQueries({ queryKey: ["portfolios"] });
      toaster.create({ title: "Portfolio created.", type: "success" });
    },
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const updatePortfolio = useMutation({
    mutationFn: ({ id, name: portfolioName }: { id: string; name: string }) =>
      updatePortfolioRequest(id, portfolioName),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ["portfolios"] });
      toaster.create({ title: "Portfolio updated.", type: "success" });
    },
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const deletePortfolio = useMutation({
    mutationFn: (id: string) => deletePortfolioRequest(id),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: ["portfolios"] }),
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const removePurchase = useMutation({
    mutationFn: ({
      portfolioId,
      purchaseId,
    }: {
      portfolioId: string;
      purchaseId: string;
    }) => removePortfolioPurchase(portfolioId, purchaseId),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: ["portfolios"] }),
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });

  if (session.isPending) return <Loading />;
  if (session.error)
    return <Text color="red.500">{session.error.message}</Text>;
  if (!session.data?.authenticated) {
    return (
      <Stack gap="4" py="8">
        <Text>Sign in to create and view your portfolios.</Text>
        <Button asChild alignSelf="flex-start">
          <Link href="/account?returnTo=%2Fportfolios">Sign in</Link>
        </Button>
      </Stack>
    );
  }
  if (portfolios.isPending) return <Loading />;
  if (portfolios.error)
    return <Text color="red.500">{portfolios.error.message}</Text>;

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
          disabled={!name.trim() || createPortfolio.isPending}
          onClick={() => createPortfolio.mutate(name.trim())}
        >
          Create portfolio
        </Button>
      </Stack>
      {portfolios.data.length ? (
        portfolios.data.map((portfolio) => {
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
                  disabled={!portfolioName.trim() || updatePortfolio.isPending}
                  onClick={() =>
                    updatePortfolio.mutate({
                      id: portfolio.id,
                      name: portfolioName.trim(),
                    })
                  }
                >
                  Save name
                </Button>
                <Button
                  variant="outline"
                  disabled={deletePortfolio.isPending}
                  onClick={() => deletePortfolio.mutate(portfolio.id)}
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
                            disabled={removePurchase.isPending}
                            onClick={() =>
                              removePurchase.mutate({
                                portfolioId: portfolio.id,
                                purchaseId: purchase.id,
                              })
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
