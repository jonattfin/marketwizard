import { ButtonGroup, Center, IconButton, Pagination } from "@chakra-ui/react";
import { LuChevronLeft, LuChevronRight } from "react-icons/lu";

export const WATCHLIST_PAGE_SIZE = 10;

export const WatchlistPagination = ({
  count,
  page,
  onPageChange,
  label,
}: {
  count: number;
  page: number;
  onPageChange: (page: number) => void;
  label: string;
}) => {
  if (count <= WATCHLIST_PAGE_SIZE) return null;

  return (
    <Center mt="4">
      <Pagination.Root
        aria-label={label}
        count={count}
        pageSize={WATCHLIST_PAGE_SIZE}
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
              <IconButton fontSize="xs" variant={{ base: "ghost", _selected: "outline" }}>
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
};