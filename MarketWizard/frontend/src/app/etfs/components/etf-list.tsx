"use client";

import { EtfThemeType } from "@/shared/types";
import { Breadcrumb, Card, Grid, Image, Input, Text } from "@chakra-ui/react";
import Link from "next/link";
import { useQuery } from "@tanstack/react-query";
import Loading from "@/shared/loading";
import { getEtfs } from "@/shared/graphql";
import { PageControls } from "@/shared/page-controls";
import { useState } from "react";
import { paginate } from "@/shared/pagination";
import { filterThemes } from "../discovery";

export function EtfList() {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const pageSize = 10;
  const { isPending, error, data } = useQuery({
    queryKey: ["etf-themes"],
    queryFn: getEtfs,
  });

  if (isPending) return <Loading />;
  if (error || !data)
    return <Text color="red.500">Unable to load ETF themes.</Text>;

  const filtered = filterThemes(data, search);
  const { currentPage, items } = paginate(filtered, page, pageSize);

  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink>ETFs</Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <Text mt="4" fontSize="2xl" fontWeight="bold">
        Discover ETFs by theme
      </Text>
      <Input
        my="4"
        aria-label="Search ETF themes"
        placeholder="Search themes"
        value={search}
        onChange={(event) => {
          setSearch(event.target.value);
          setPage(1);
        }}
      />
      <Text mb="4">{filtered.length} themes found</Text>
      {filtered.length === 0 && <Text>No themes match your search.</Text>}
      <Grid
        templateColumns={{
          base: "1fr",
          md: "repeat(2, 1fr)",
          lg: "repeat(3, 1fr)",
        }}
        gap="6"
      >
        {items.map((etf) => (
          <div key={etf.id}>
            <EtfCard etf={etf} />
          </div>
        ))}
      </Grid>
      <br />
      <PageControls
        count={filtered.length}
        page={currentPage}
        pageSize={pageSize}
        onPageChange={setPage}
      />
    </>
  );
}

type EtfCardType = {
  readonly etf: EtfThemeType;
};

function EtfCard({ etf }: EtfCardType) {
  return (
    <Link href={`/etfs/theme/${encodeURIComponent(etf.theme)}`}>
      <Card.Root overflow="hidden" variant={"subtle"}>
        <Image src={`${etf.imageUrl}`} height={250} alt=""></Image>
        <Card.Body gap="2">
          <Card.Title data-testid={etf.id}>{etf.name}</Card.Title>
        </Card.Body>
      </Card.Root>
    </Link>
  );
}
