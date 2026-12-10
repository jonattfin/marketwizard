"use client";

import { useMutation, useQuery } from "@apollo/client/react";
import { Button, Input, Popover, Portal, Stack, Text } from "@chakra-ui/react";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { toaster } from "@/components/ui/toaster";
import {
  AddEtfPurchaseDocument,
  CreatePortfolioDocument,
  PersonalOverviewSummaryDocument,
  PortfolioConnectionDocument,
  SessionDocument,
} from "@/gql/generated";

type AddToPortfolioButtonProps = {
  isin: string;
  theme?: string;
};

export const AddToPortfolioButton = ({
  isin,
  theme,
}: Readonly<AddToPortfolioButtonProps>) => {
  const router = useRouter();
  const [open, setOpen] = useState(false);
  const [name, setName] = useState("");
  const [pricePerShare, setPricePerShare] = useState("");
  const [shares, setShares] = useState("");
  const [isSaving, setIsSaving] = useState(false);
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const session = useQuery(SessionDocument);
  const authenticated = session.data?.session.authenticated === true;
  const portfolios = useQuery(PortfolioConnectionDocument, {
    variables: { first: 10, after: cursors[cursors.length - 1] },
    skip: !authenticated,
  });
  const refetchQueries = [
    PortfolioConnectionDocument,
    PersonalOverviewSummaryDocument,
  ];
  const [addEtfPurchase] = useMutation(AddEtfPurchaseDocument, {
    refetchQueries,
    awaitRefetchQueries: true,
  });
  const [createPortfolio] = useMutation(CreatePortfolioDocument, {
    refetchQueries,
    awaitRefetchQueries: true,
  });
  const validEtf = Boolean(
    theme && /^[1-9]\d*$/.test(isin) && Number.isSafeInteger(Number(isin)),
  );
  const parsedPrice = Number(pricePerShare);
  const parsedShares = Number(shares);
  const validPurchase =
    Number.isFinite(parsedPrice) &&
    parsedPrice > 0 &&
    Number.isFinite(parsedShares) &&
    parsedShares > 0;

  const addToPortfolio = async (portfolioId: string) => {
    if (!theme || !validEtf || !validPurchase) return;

    setIsSaving(true);
    try {
      await addEtfPurchase({
        variables: {
          portfolioId,
          theme,
          isin: Number(isin),
          pricePerShare: parsedPrice,
          shares: parsedShares,
        },
      });
      setOpen(false);
      setPricePerShare("");
      setShares("");
      toaster.create({
        title: "ETF purchase added to portfolio.",
        type: "success",
      });
    } catch (error) {
      toaster.create({
        title:
          error instanceof Error ? error.message : "Unable to add this ETF.",
        type: "error",
      });
    } finally {
      setIsSaving(false);
    }
  };

  const createAndAdd = async () => {
    if (!name.trim() || !theme || !validEtf || !validPurchase) return;

    setIsSaving(true);
    try {
      const { data } = await createPortfolio({
        variables: { name: name.trim() },
      });
      if (!data) throw new Error("Unable to create the portfolio.");
      setName("");
      await addEtfPurchase({
        variables: {
          portfolioId: data.createPortfolio.id,
          theme,
          isin: Number(isin),
          pricePerShare: parsedPrice,
          shares: parsedShares,
        },
      });
      setOpen(false);
      setPricePerShare("");
      setShares("");
      toaster.create({
        title: "Portfolio created and ETF purchase added.",
        type: "success",
      });
    } catch (error) {
      toaster.create({
        title:
          error instanceof Error
            ? error.message
            : "Unable to create the portfolio.",
        type: "error",
      });
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <Popover.Root
      open={open && authenticated}
      onOpenChange={(event) => setOpen(event.open)}
    >
      <Popover.Trigger asChild>
        <Button
          disabled={!validEtf || session.loading}
          onClick={(event) => {
            if (!authenticated) {
              event.preventDefault();
              const returnTo = `/etfs/isin/${encodeURIComponent(isin)}${theme ? `?theme=${encodeURIComponent(theme)}` : ""}`;
              router.push(`/account?returnTo=${encodeURIComponent(returnTo)}`);
            }
          }}
        >
          Add to portfolio
        </Button>
      </Popover.Trigger>
      <Portal>
        <Popover.Positioner>
          <Popover.Content>
            <Popover.Arrow />
            <Popover.Body>
              <Stack gap="3">
                <Text fontWeight="semibold">Add ETF purchase</Text>
                <Input
                  aria-label="Price per share"
                  type="number"
                  min="0.000001"
                  step="0.000001"
                  value={pricePerShare}
                  onChange={(event) => setPricePerShare(event.target.value)}
                  placeholder="Price per share"
                />
                <Input
                  aria-label="Number of shares"
                  type="number"
                  min="0.000001"
                  step="0.000001"
                  value={shares}
                  onChange={(event) => setShares(event.target.value)}
                  placeholder="Number of shares"
                />
                {portfolios.loading ? <Text>Loading portfolios...</Text> : null}
                {portfolios.error ? (
                  <Text color="red.500">{portfolios.error.message}</Text>
                ) : null}
                {portfolios.data?.portfolioConnection?.nodes?.map((portfolio) => (
                  <Button
                    key={portfolio.id}
                    variant="outline"
                    disabled={isSaving || !validPurchase}
                    onClick={() => addToPortfolio(portfolio.id)}
                  >
                    Add to {portfolio.name}
                  </Button>
                ))}
                {portfolios.data?.portfolioConnection && (
                  <Stack direction="row" justify="space-between">
                    <Button
                      size="sm"
                      disabled={cursors.length === 1 || portfolios.loading}
                      onClick={() =>
                        setCursors((pages) => pages.slice(0, -1))
                      }
                    >
                      Previous
                    </Button>
                    <Button
                      size="sm"
                      disabled={
                        !portfolios.data.portfolioConnection.pageInfo
                          .hasNextPage ||
                        !portfolios.data.portfolioConnection.pageInfo.endCursor ||
                        portfolios.loading
                      }
                      onClick={() => {
                        const cursor =
                          portfolios.data?.portfolioConnection?.pageInfo
                            .endCursor;
                        if (cursor) setCursors((pages) => [...pages, cursor]);
                      }}
                    >
                      Next
                    </Button>
                  </Stack>
                )}
                <Input
                  aria-label="New portfolio name"
                  placeholder="New portfolio name"
                  value={name}
                  maxLength={100}
                  onChange={(event) => setName(event.target.value)}
                />
                <Button
                  disabled={!name.trim() || !validPurchase || isSaving}
                  onClick={createAndAdd}
                >
                  Create portfolio and add ETF
                </Button>
              </Stack>
            </Popover.Body>
          </Popover.Content>
        </Popover.Positioner>
      </Portal>
    </Popover.Root>
  );
};
