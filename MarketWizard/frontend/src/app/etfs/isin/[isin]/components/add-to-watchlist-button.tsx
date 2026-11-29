"use client";

import { Button, Input, Popover, Portal, Stack, Text } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { toaster } from "@/components/ui/toaster";
import { apiRequest } from "@/shared/api";
import { queryClient } from "@/shared/queryClient";
import type { SessionType, WatchListType } from "@/shared/types";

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
  const session = useQuery({
    queryKey: ["session"],
    queryFn: () => apiRequest<SessionType>("/api/auth/me"),
  });
  const watchlists = useQuery({
    queryKey: ["watchlists"],
    queryFn: () => apiRequest<WatchListType[]>("/api/watchlists"),
    enabled: session.data?.authenticated === true,
  });
  const validEtf = Boolean(
    theme && /^[1-9]\d*$/.test(isin) && Number.isSafeInteger(Number(isin)),
  );

  const addToWatchlist = async (watchlistId: string) => {
    if (!theme || !validEtf) return;

    setIsSaving(true);
    try {
      await apiRequest(`/api/watchlists/${watchlistId}/items`, {
        method: "POST",
        body: JSON.stringify({ theme, isin: Number(isin) }),
      });
      await queryClient.invalidateQueries({ queryKey: ["watchlists"] });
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
      const watchlist = await apiRequest<WatchListType>("/api/watchlists", {
        method: "POST",
        body: JSON.stringify({ name: name.trim() }),
      });
      setName("");
      await queryClient.invalidateQueries({ queryKey: ["watchlists"] });
      await apiRequest(`/api/watchlists/${watchlist.id}/items`, {
        method: "POST",
        body: JSON.stringify({ theme, isin: Number(isin) }),
      });
      await queryClient.invalidateQueries({ queryKey: ["watchlists"] });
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
      open={open && session.data?.authenticated === true}
      onOpenChange={(event) => setOpen(event.open)}
    >
      <Popover.Trigger asChild>
        <Button
          disabled={!validEtf || session.isPending}
          onClick={(event) => {
            if (session.data?.authenticated !== true) {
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
                {watchlists.isPending ? (
                  <Text>Loading watchlists...</Text>
                ) : null}
                {watchlists.error ? (
                  <Text color="red.500">{watchlists.error.message}</Text>
                ) : null}
                {watchlists.data?.map((watchlist) => (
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
