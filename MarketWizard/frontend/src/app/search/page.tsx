"use client";

import { useQuery } from "@apollo/client/react";
import { Box, Breadcrumb, Button, Card, Grid, Text } from "@chakra-ui/react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { Suspense } from "react";
import { GlobalSearchDocument } from "@/gql/generated";

function SearchResults() {
  const searchParams = useSearchParams();
  const query = searchParams.get("q")?.trim() ?? "";
  const result = useQuery(GlobalSearchDocument, {
    variables: { search: query, limit: 20 },
    skip: query.length === 0,
  });

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>Search</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>

      <Text mt="4" fontSize="2xl" fontWeight="bold">
        Search results
      </Text>

      {!query && <Text mt="4">Enter a search in the header.</Text>}
      {result.loading && <Text mt="4">Searching...</Text>}
      {result.error && <Text mt="4" color="red.500">Search is temporarily unavailable.</Text>}

      {query && !result.loading && !result.error && (
        <>
          <Text my="4" color="fg.muted">
            Results for "{query}"
          </Text>
          {result.data?.globalSearch.groups.map((group) => (
            <Box key={group.type} mb="6">
              <Text mb="3" fontSize="lg" fontWeight="bold">{group.label}</Text>
              <Grid
                templateColumns={{ base: "1fr", md: "repeat(2, 1fr)", lg: "repeat(3, 1fr)" }}
                gap="4"
              >
                {group.items.map((item) => (
                  <Link key={`${item.type}-${item.id}`} href={item.href}>
                    <Card.Root variant="subtle" height="full">
                      <Card.Body gap="1">
                        {item.symbol && <Text fontWeight="bold">{item.symbol}</Text>}
                        <Card.Title>{item.title}</Card.Title>
                        {item.subtitle && <Text color="fg.muted">{item.subtitle}</Text>}
                      </Card.Body>
                    </Card.Root>
                  </Link>
                ))}
              </Grid>
            </Box>
          ))}
          {result.data?.globalSearch.groups.length === 0 && (
            <Text>No results found for "{query}".</Text>
          )}
          <Button asChild variant="outline" mt="2">
            <Link href="/">Back to dashboard</Link>
          </Button>
        </>
      )}
    </>
  );
}

export default function SearchPage() {
  return (
    <Suspense fallback={<Text>Loading search...</Text>}>
      <SearchResults />
    </Suspense>
  );
}
