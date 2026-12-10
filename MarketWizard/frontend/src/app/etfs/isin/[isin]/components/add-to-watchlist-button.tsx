"use client";

import { useMutation, useQuery } from "@apollo/client/react";
import { Button, Input, Popover, Portal, Stack, Text } from "@chakra-ui/react";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { toaster } from "@/components/ui/toaster";
import {
  AddEtfToWatchlistDocument,
  CreateWatchlistDocument,
  SessionDocument,
  WatchlistConnectionDocument,
  WatchlistsDocument,
} from "@/gql/generated";

type AddToWatchlistButtonProps = {
  isin: string;
  theme?: string;
};

export const AddToWatchlistButton = ({
  isin,
  theme,
}: Readonly<AddToWatchlistButtonProps>) => {
  const router = useRouter();
  const [open, setOpen] = useState(false);
  const [name, setName] = useState("");
  const [isSaving, setIsSaving] = useState(false);
  const session = useQuery(SessionDocument);
  const authenticated = session.data?.session.authenticated === true;
  const watchlists = useQuery(WatchlistsDocument, {
    skip: !authenticated,
  });
  const refetchQueries = [WatchlistsDocument, WatchlistConnectionDocument];
  const [addEtfToWatchlist] = useMutation(AddEtfToWatchlistDocument, {
    refetchQueries,
    awaitRefetchQueries: true,
  });
  const [createWatchlist] = useMutation(CreateWatchlistDocument, {
    refetchQueries,
    awaitRefetchQueries: true,
  });
  const validEtf = Boolean(
    theme && /^[1-9]\d*$/.test(isin) && Number.isSafeInteger(Number(isin)),
  );

  const addToWatchlist = async (watchlistId: string) => {
    if (!theme || !validEtf) return;

    setIsSaving(true);
    try {
      await addEtfToWatchlist({
        variables: { watchlistId, theme, isin: Number(isin) },
      });
      setOpen(false);
      toaster.create({ title: "ETF added to watchlist.", type: "success" });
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
    if (!name.trim() || !theme || !validEtf) return;

    setIsSaving(true);
    try {
      const { data } = await createWatchlist({
        variables: { name: name.trim() },
      });
      if (!data) throw new Error("Unable to create the watchlist.");
      setName("");
      await addEtfToWatchlist({
        variables: {
          watchlistId: data.createWatchlist.id,
          theme,
          isin: Number(isin),
        },
      });
      setOpen(false);
      toaster.create({
        title: "Watchlist created and ETF added.",
        type: "success",
      });
    } catch (error) {
      toaster.create({
        title:
          error instanceof Error
            ? error.message
            : "Unable to create the watchlist.",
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
          Add to watchlist
        </Button>
      </Popover.Trigger>
      <Portal>
        <Popover.Positioner>
          <Popover.Content>
            <Popover.Arrow />
            <Popover.Body>
              <Stack gap="3">
                <Text fontWeight="semibold">Choose a watchlist</Text>
                {watchlists.loading ? <Text>Loading watchlists...</Text> : null}
                {watchlists.error ? (
                  <Text color="red.500">{watchlists.error.message}</Text>
                ) : null}
                {watchlists.data?.watchlists.map((watchlist) => (
                  <Button
                    key={watchlist.id}
                    variant="outline"
                    disabled={isSaving}
                    onClick={() => addToWatchlist(watchlist.id)}
                  >
                    {watchlist.name}
                  </Button>
                ))}
                <Input
                  aria-label="New watchlist name"
                  placeholder="New watchlist name"
                  value={name}
                  maxLength={100}
                  onChange={(event) => setName(event.target.value)}
                />
                <Button
                  disabled={!name.trim() || isSaving}
                  onClick={createAndAdd}
                >
                  Create watchlist and add ETF
                </Button>
              </Stack>
            </Popover.Body>
          </Popover.Content>
        </Popover.Positioner>
      </Portal>
    </Popover.Root>
  );
};
