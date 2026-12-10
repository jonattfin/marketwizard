import { Badge, Flex, Text } from "@chakra-ui/react";
import dayjs from "dayjs";

export const lastUpdatedAt = (date?: Date | string | null) => {
  const parsed = date == null ? null : dayjs(date);
  const updatedAt = parsed?.isValid()
    ? `Updated at: ${parsed.format("MMM D, YYYY h:mm A")}`
    : "Update time unavailable";

  return (
    <Flex justify="flex-end">
      <Text textStyle={"sm"} color={"gray.500"}>
        <Badge variant={"subtle"} size={"xs"}>
          {updatedAt}
        </Badge>
      </Text>
    </Flex>
  );
};

export const COUNTRY_CODES = [
  "AUS",
  "CHN",
  "DEU",
  "ESP",
  "FRA",
  "GBR",
  "IND",
  "JPN",
  "KOR",
  "USA",
];
