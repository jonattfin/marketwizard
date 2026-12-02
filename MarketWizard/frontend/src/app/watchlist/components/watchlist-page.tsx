"use client";

import { Breadcrumb, Button, Input, Stack, Text } from "@chakra-ui/react";
import { useMutation, useQuery } from "@tanstack/react-query";
import Link from "next/link";
import { useState } from "react";
import { AccordionWatchlist } from "@/app/watchlist/components/accordion-watchlist";
import { WATCHLIST_PAGE_SIZE } from "@/app/watchlist/components/watchlist-pagination";
import { getWatchlistPage } from "@/app/watchlist/watchlist-connection";
import { toaster } from "@/components/ui/toaster";
import {
  createWatchlist as createWatchlistRequest,
  deleteWatchlist as deleteWatchlistRequest,
  getSession,
  updateWatchlist as updateWatchlistRequest,
} from "@/shared/graphql";
import Loading from "@/shared/loading";
import { queryClient } from "@/shared/queryClient";

const WatchlistPage = () => {
  const [name, setName] = useState("");
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const after = cursors[cursors.length - 1];
  const session = useQuery({
    queryKey: ["session"],
    queryFn: getSession,
  });
  const watchlists = useQuery({
    queryKey: ["watchlists", "page", after],
    queryFn: () => getWatchlistPage(WATCHLIST_PAGE_SIZE, after),
    enabled: session.data?.authenticated === true,
  });
  const createWatchlist = useMutation({
    mutationFn: (watchlistName: string) =>
      createWatchlistRequest(watchlistName),
    onSuccess: async () => {
      setName("");
      setCursors([null]);
      await queryClient.invalidateQueries({ queryKey: ["watchlists"] });
      toaster.create({ title: "Watchlist created.", type: "success" });
    },
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const updateWatchlist = useMutation({
    mutationFn: ({ id, name: watchlistName }: { id: string; name: string }) =>
      updateWatchlistRequest(id, watchlistName),
    onSuccess: () => {
      setCursors([null]);
      return queryClient.invalidateQueries({ queryKey: ["watchlists"] });
    },
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const deleteWatchlist = useMutation({
    mutationFn: (id: string) => deleteWatchlistRequest(id),
    onSuccess: () => {
      setCursors([null]);
      return queryClient.invalidateQueries({ queryKey: ["watchlists"] });
    },
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });

  if (session.isPending) return <Loading />;
  if (session.error)
    return <Text color="red.500">{session.error.message}</Text>;
  if (!session.data?.authenticated) {
    return (
      <Stack gap="4" py="8">
        <Text>Sign in to create and view your watchlists.</Text>
        <Button asChild alignSelf="flex-start">
          <Link href="/account?returnTo=%2Fwatchlist">Sign in</Link>
        </Button>
      </Stack>
    );
  }
  if (watchlists.isPending) return <Loading />;
  if (watchlists.error)
    return <Text color="red.500">{watchlists.error.message}</Text>;

  const handleUpdate = async (id: string, watchlistName: string) => {
    try {
      await updateWatchlist.mutateAsync({ id, name: watchlistName });
    } catch {
      // Mutation error notification is handled by the mutation.
    }
  };
  const handleDelete = async (id: string) => {
    try {
      await deleteWatchlist.mutateAsync(id);
    } catch {
      // Mutation error notification is handled by the mutation.
    }
  };

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink data-testid="watchlist-link">
              Watchlist
            </Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Stack direction="row" maxW="md" py="5">
        <Input
          aria-label="Watchlist name"
          placeholder="Watchlist name"
          maxLength={100}
          value={name}
          onChange={(event) => setName(event.target.value)}
        />
        <Button
          disabled={!name.trim() || createWatchlist.isPending}
          onClick={() => createWatchlist.mutate(name.trim())}
        >
          Create watchlist
        </Button>
      </Stack>
      {watchlists.data.nodes.length ? (
        <AccordionWatchlist
          watchlists={watchlists.data.nodes}
          handleUpdate={handleUpdate}
          handleDelete={handleDelete}
        />
      ) : (
        <Text>{cursors.length === 1 ? "Create your first watchlist to save ETFs." : "No watchlists on this page."}</Text>
      )}
      {(cursors.length > 1 || watchlists.data.pageInfo.hasNextPage) && (
        <Stack direction="row" aria-label="Watchlists pagination" mt="4">
          <Button disabled={cursors.length === 1} onClick={() => setCursors((pages) => pages.slice(0, -1))}>Previous page</Button>
          <Button
            disabled={!watchlists.data.pageInfo.hasNextPage || !watchlists.data.pageInfo.endCursor}
            onClick={() => {
              const cursor = watchlists.data.pageInfo.endCursor;
              if (cursor) setCursors((pages) => [...pages, cursor]);
            }}
          >Next page</Button>
        </Stack>
      )}
    </>
  );
};

export default WatchlistPage;
