import dayjs from "dayjs";
import { Text, Flex, Badge } from "@chakra-ui/react";

export const lastUpdatedAt = (date?: Date) => {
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
