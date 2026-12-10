"use client";

import { useMutation, useQuery } from "@apollo/client/react";
import { Breadcrumb, Button, Input, Stack, Text } from "@chakra-ui/react";
import Link from "next/link";
import { useState } from "react";
import { AccordionWatchlist } from "@/app/watchlist/components/accordion-watchlist";
import { WATCHLIST_PAGE_SIZE } from "@/app/watchlist/components/watchlist-pagination";
import { toaster } from "@/components/ui/toaster";
import {
  CreateWatchlistDocument,
  DeleteWatchlistDocument,
  SessionDocument,
  UpdateWatchlistDocument,
  WatchlistConnectionDocument,
  WatchlistsDocument,
} from "@/gql/generated";
import Loading from "@/shared/loading";

const WatchlistPage = () => {
  const [name, setName] = useState("");
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const after = cursors[cursors.length - 1];
  const session = useQuery(SessionDocument);
  const authenticated = session.data?.session.authenticated === true;
  const watchlists = useQuery(WatchlistConnectionDocument, {
    variables: { first: WATCHLIST_PAGE_SIZE, after },
    skip: !authenticated,
  });
  const refetchQueries = [WatchlistConnectionDocument, WatchlistsDocument];
  const mutationOptions = {
    refetchQueries,
    awaitRefetchQueries: true,
    onError: (error: Error) =>
      toaster.create({ title: error.message, type: "error" as const }),
  };
  const [createWatchlist, createState] = useMutation(CreateWatchlistDocument, {
    ...mutationOptions,
    onCompleted: () => {
      setName("");
      setCursors([null]);
      toaster.create({ title: "Watchlist created.", type: "success" });
    },
  });
  const [updateWatchlist] = useMutation(UpdateWatchlistDocument, {
    ...mutationOptions,
    onCompleted: () => setCursors([null]),
  });
  const [deleteWatchlist] = useMutation(DeleteWatchlistDocument, {
    ...mutationOptions,
    onCompleted: () => setCursors([null]),
  });

  if (session.loading) return <Loading />;
  if (session.error)
    return <Text color="red.500">{session.error.message}</Text>;
  if (!authenticated) {
    return (
      <Stack gap="4" py="8">
        <Text>Sign in to create and view your watchlists.</Text>
        <Button asChild alignSelf="flex-start">
          <Link href="/account?returnTo=%2Fwatchlist">Sign in</Link>
        </Button>
      </Stack>
    );
  }
  if (watchlists.loading && !watchlists.data) return <Loading />;
  if (watchlists.error)
    return <Text color="red.500">{watchlists.error.message}</Text>;

  const page = watchlists.data?.watchlistConnection;
  if (!page) return <Text color="red.500">Unable to load watchlists.</Text>;

  const handleUpdate = async (id: string, watchlistName: string) => {
    try {
      await updateWatchlist({ variables: { id, name: watchlistName } });
    } catch {
      // Mutation error notification is handled by the mutation.
    }
  };
  const handleDelete = async (id: string) => {
    try {
      await deleteWatchlist({ variables: { id } });
    } catch {
      // Mutation error notification is handled by the mutation.
    }
  };
  const handleCreate = async () => {
    try {
      await createWatchlist({ variables: { name: name.trim() } });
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
          disabled={!name.trim() || createState.loading}
          onClick={() => void handleCreate()}
        >
          Create watchlist
        </Button>
      </Stack>
      {(page.nodes ?? []).length ? (
        <AccordionWatchlist
          watchlists={(page.nodes ?? []).map((watchlist) => ({
            ...watchlist,
            itemsConnection: watchlist.itemsConnection ?? { totalCount: 0 },
          }))}
          handleUpdate={handleUpdate}
          handleDelete={handleDelete}
        />
      ) : (
        <Text>
          {cursors.length === 1
            ? "Create your first watchlist to save ETFs."
            : "No watchlists on this page."}
        </Text>
      )}
      {(cursors.length > 1 || page.pageInfo.hasNextPage) && (
        <Stack direction="row" aria-label="Watchlists pagination" mt="4">
          <Button
            disabled={cursors.length === 1 || watchlists.loading}
            onClick={() => setCursors((pages) => pages.slice(0, -1))}
          >
            Previous page
          </Button>
          <Button
            disabled={
              !page.pageInfo.hasNextPage ||
              !page.pageInfo.endCursor ||
              watchlists.loading
            }
            onClick={() => {
              const cursor = page.pageInfo.endCursor;
              if (cursor) setCursors((pages) => [...pages, cursor]);
            }}
          >
            Next page
          </Button>
        </Stack>
      )}
    </>
  );
};

export default WatchlistPage;
