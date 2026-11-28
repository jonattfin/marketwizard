"use client";

import { ButtonGroup, Center, IconButton, Pagination } from "@chakra-ui/react";
import { LuChevronLeft, LuChevronRight } from "react-icons/lu";

type PageControlsProps = {
  count: number;
  page: number;
  pageSize: number;
  onPageChange: (page: number) => void;
};

export function PageControls({
  count,
  page,
  pageSize,
  onPageChange,
}: PageControlsProps) {
  if (count <= pageSize) return null;

  return (
    <Center mt="4">
      <Pagination.Root
        count={count}
        pageSize={pageSize}
        page={page}
        onPageChange={(details) => onPageChange(details.page)}
      >
        <ButtonGroup variant="ghost" size="xs" wrap="wrap" css={{ "& button": { minWidth: "24px", height: "24px", fontSize: "10px", paddingInline: "0" } }}>
          <Pagination.PrevTrigger asChild>
            <IconButton aria-label="Previous page">
              <LuChevronLeft />
            </IconButton>
          </Pagination.PrevTrigger>
          <Pagination.Items
            render={(item) => (
              <IconButton
                aria-label={`Page ${item.value}`}
                fontSize="xs"
                variant={{ base: "ghost", _selected: "outline" }}
              >
                {item.value}
              </IconButton>
            )}
          />
          <Pagination.NextTrigger asChild>
            <IconButton aria-label="Next page">
              <LuChevronRight />
            </IconButton>
          </Pagination.NextTrigger>
        </ButtonGroup>
      </Pagination.Root>
    </Center>
  );
}
