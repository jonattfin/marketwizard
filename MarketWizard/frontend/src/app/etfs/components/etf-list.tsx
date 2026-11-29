"use client";

import { EtfThemeType } from "@/shared/types";
import { Breadcrumb, Card, Grid, Image } from "@chakra-ui/react";
import Link from "next/link";
import { useQuery } from "@tanstack/react-query";
import Loading from "@/shared/loading";
import { getEtfPage } from "@/shared/graphql";
import { PageControls } from "@/shared/page-controls";
import { useState } from "react";

const useEtfThemes = (pageNumber: number, pageSize: number) => {
  const { isPending, error, data } = useQuery<{
    numberOfEtfThemes: number;
    items: EtfThemeType[];
  }>({
    queryKey: ["etf", pageNumber, pageSize],
    queryFn: () => getEtfPage(pageNumber, pageSize),
  });

  return { isPending, error, data: data ?? { numberOfEtfThemes: 0, items: [] } };
};

export function EtfList() {
  const [page, setPage] = useState(1);
  const pageSize = 10;
  const { isPending, error, data } = useEtfThemes(page, pageSize);

  if (isPending) return <Loading />;
  if (error) return `Page ${JSON.stringify(error)}`;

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
      <div>&nbsp;</div>
      <Grid
        templateColumns={{
          base: "1fr",
          md: "repeat(2, 1fr)",
          lg: "repeat(3, 1fr)",
        }}
        gap="6"
      >
        {data.items.map((etf) => (
          <div key={etf.id}>
            <EtfCard etf={etf} />
          </div>
        ))}
      </Grid>
      <br />
      <PageControls
        count={data.numberOfEtfThemes}
        page={page}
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
    <Link href={`/etfs/theme/${etf.theme}`}>
      <Card.Root overflow="hidden" variant={"subtle"}>
        <Image src={`${etf.imageUrl}`} height={250} alt=""></Image>
        <Card.Body gap="2">
          <Card.Title data-testid={etf.id}>{etf.name}</Card.Title>
        </Card.Body>
      </Card.Root>
    </Link>
  );
}
