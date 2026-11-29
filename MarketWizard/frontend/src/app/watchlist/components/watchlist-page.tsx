"use client";

import { Breadcrumb, Button, Input, Stack, Text } from "@chakra-ui/react";
import { useMutation, useQuery } from "@tanstack/react-query";
import Link from "next/link";
import { useState } from "react";
import { AccordionWatchlist } from "@/app/watchlist/components/accordion-watchlist";
import { toaster } from "@/components/ui/toaster";
import { apiRequest } from "@/shared/api";
import Loading from "@/shared/loading";
import { queryClient } from "@/shared/queryClient";
import type { SessionType, WatchListType } from "@/shared/types";

const WatchlistPage = () => {
  const [name, setName] = useState("");
  const session = useQuery({
    queryKey: ["session"],
    queryFn: () => apiRequest<SessionType>("/api/auth/me"),
  });
  const watchlists = useQuery({
    queryKey: ["watchlists"],
    queryFn: () => apiRequest<WatchListType[]>("/api/watchlists"),
    enabled: session.data?.authenticated === true,
  });
  const createWatchlist = useMutation({
    mutationFn: (watchlistName: string) =>
      apiRequest<WatchListType>("/api/watchlists", {
        method: "POST",
        body: JSON.stringify({ name: watchlistName }),
      }),
    onSuccess: async () => {
      setName("");
      await queryClient.invalidateQueries({ queryKey: ["watchlists"] });
      toaster.create({ title: "Watchlist created.", type: "success" });
    },
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const updateWatchlist = useMutation({
    mutationFn: ({ id, name: watchlistName }: { id: string; name: string }) =>
      apiRequest<WatchListType>(`/api/watchlists/${id}`, {
        method: "PUT",
        body: JSON.stringify({ name: watchlistName }),
      }),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: ["watchlists"] }),
    onError: (error) => toaster.create({ title: error.message, type: "error" }),
  });
  const deleteWatchlist = useMutation({
    mutationFn: (id: string) =>
      apiRequest(`/api/watchlists/${id}`, { method: "DELETE" }),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: ["watchlists"] }),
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
      {watchlists.data.length ? (
        <AccordionWatchlist
          watchlists={watchlists.data}
          handleUpdate={handleUpdate}
          handleDelete={handleDelete}
        />
      ) : (
        <Text>Create your first watchlist to save ETFs.</Text>
      )}
    </>
  );
};

export default WatchlistPage;
