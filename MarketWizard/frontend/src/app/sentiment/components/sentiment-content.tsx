"use client";

import { useQuery } from "@apollo/client/react";
import { Badge, Grid, GridItem, Heading, Stack, Text } from "@chakra-ui/react";
import {
  CartesianGrid,
  Line,
  LineChart as RechartsLineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { SentimentDocument } from "@/gql/generated";
import type { SentimentPointType } from "@/shared/types";

const SentimentContent = () => {
  const { loading, error, data } = useQuery(SentimentDocument);
  const sentiment = data?.sentiment;

  if (loading) return <Text>Loading sentiment data…</Text>;
  if (error)
    return (
      <Text role="alert">Unable to load sentiment data: {error.message}</Text>
    );
  if (!sentiment)
    return (
      <Text>
        No sentiment data is available yet. Please check back after the next
        data refresh.
      </Text>
    );

  return (
    <Stack gap="8">
      <Stack gap="2">
        <Text>Current Fear &amp; Greed Index</Text>
        <Heading size="4xl">{sentiment.score.toFixed(1)}</Heading>
        <Badge
          alignSelf="flex-start"
          colorPalette={ratingColor(sentiment.rating)}
          size="lg"
        >
          {sentiment.rating}
        </Badge>
        <Text color="fg.muted">Updated {formatDate(sentiment.date)}</Text>
      </Stack>

      <section aria-label="Fear and Greed Index history">
        <Heading size="md" mb="3">
          Index history
        </Heading>
        <HistoryChart points={sentiment.history} label="Fear & Greed Index" />
      </section>

      <Stack gap="6">
        <Heading size="lg">Seven market indicators</Heading>
        {sentiment.indicators.map((indicator) => (
          <Grid
            key={indicator.key}
            templateColumns={{ base: "1fr", lg: "repeat(3, 1fr)" }}
            gap="6"
            borderBottomWidth="1px"
            pb="6"
          >
            <GridItem colSpan={{ base: 1, lg: 2 }}>
              <Stack gap="2">
                <Heading size="md">{indicator.name}</Heading>
                <Text color="fg.muted">
                  CNN underlying value (source units) over time
                </Text>
                <HistoryChart
                  points={indicator.history}
                  label={indicator.name}
                />
              </Stack>
            </GridItem>
            <GridItem>
              <Stack gap="2">
                <Badge
                  alignSelf="flex-start"
                  colorPalette={ratingColor(indicator.rating)}
                  size="lg"
                >
                  {indicator.rating}
                </Badge>
                <Text>{indicator.value.toFixed(2)}</Text>
              </Stack>
            </GridItem>
          </Grid>
        ))}
      </Stack>
    </Stack>
  );
};

const HistoryChart = ({
  points,
  label,
}: {
  points: SentimentPointType[];
  label: string;
}) => {
  if (!points.length)
    return <Text color="fg.muted">No historical values are available.</Text>;

  const chartData = points.map((point) => ({
    ...point,
    dateLabel: new Date(point.date).toLocaleDateString(undefined, {
      month: "short",
      year: "2-digit",
    }),
  }));

  return (
    <ResponsiveContainer width="100%" height={220}>
      <RechartsLineChart data={chartData}>
        <CartesianGrid strokeDasharray="3 3" />
        <XAxis dataKey="dateLabel" minTickGap={24} />
        <YAxis />
        <Tooltip
          labelFormatter={(_, items) => items[0]?.payload?.date ?? label}
        />
        <Line
          dataKey="value"
          name={label}
          stroke="#3182ce"
          strokeWidth={2}
          dot={false}
          isAnimationActive={false}
        />
      </RechartsLineChart>
    </ResponsiveContainer>
  );
};

function ratingColor(rating: string): "red" | "orange" | "gray" | "green" {
  const normalized = rating.toLowerCase();
  if (normalized.includes("extreme fear")) return "red";
  if (normalized.includes("fear")) return "orange";
  if (normalized.includes("greed")) return "green";
  return "gray";
}

function formatDate(date: string): string {
  return new Date(date).toLocaleString();
}

export default SentimentContent;
