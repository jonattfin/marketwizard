import { Badge } from "@chakra-ui/react";

export const CountryBadge = ({ country }: { country?: string | null }) => {
  if (!country?.trim()) return null;

  return (
    <Badge size="sm" variant="subtle" marginInlineStart="2" fontSize="10px">
      {country}
    </Badge>
  );
};