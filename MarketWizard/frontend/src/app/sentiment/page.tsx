import { Blockquote, Breadcrumb, Link, Stack, Text } from "@chakra-ui/react";
import type { Metadata } from "next";
import SentimentContent from "@/app/sentiment/components/sentiment-content";

export const metadata: Metadata = {
  title: "Investor Sentiment - Market Wizard",
  description: "...",
};

export default function Sentiment() {
  return (
    <>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink data-testid={"sentiment-link"}>
              Fear & Greed Index
            </Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>

      <Stack gap="3">
        <div>&nbsp;</div>
        <Text textStyle="m">What emotion is driving the market now?</Text>
        <Link variant="underline" href={"#faq"}>
          Learn more about the index
        </Link>
      </Stack>
      <div>&nbsp;</div>
      <Blockquote.Root>
        <Blockquote.Content>FEAR &amp; GREED INDEX</Blockquote.Content>
      </Blockquote.Root>
      <SentimentContent />
      <div>&nbsp;</div>
      <div id={"faq"}>
        <Blockquote.Root>
          <Blockquote.Content>FEAR & GREED INDEX FAQs</Blockquote.Content>
        </Blockquote.Root>

        <div>&nbsp;</div>
        <Stack separator={<div>&nbsp;</div>}>
          <Text textStyle="xl">
            What is the CNN Business Fear & Greed Index?
          </Text>
          <Text textStyle="l">
            The Fear & Greed Index is a way to gauge stock market movements and
            whether stocks are fairly priced. The theory is based on the logic
            that excessive fear tends to drive down share prices, and too much
            greed tends to have the opposite effect.
          </Text>

          <Text textStyle="xl">How is Fear & Greed Calculated?</Text>
          <Text textStyle="l">
            The Fear & Greed Index is a compilation of seven different
            indicators that measure some aspect of stock market behavior. They
            are market momentum, stock price strength, stock price breadth, put
            and call options, junk bond demand, market volatility, and safe
            haven demand. The index tracks how much these individual indicators
            deviate from their averages compared to how much they normally
            diverge. The index gives each indicator equal weighting in
            calculating a score from 0 to 100, with 100 representing maximum
            greediness and 0 signaling maximum fear.
          </Text>

          <Text textStyle="xl">
            How often is the Fear & Greed Index calculated?
          </Text>
          <Text textStyle="l">
            Every component and the Index are calculated as soon as new data
            becomes available.
          </Text>

          <Text textStyle="xl">How to use Fear & Greed Index?</Text>
          <Text textStyle="l">
            The Fear & Greed Index is used to gauge the mood of the market. Many
            investors are emotional and reactionary, and fear and greed
            sentiment indicators can alert investors to their own emotions and
            biases that can influence their decisions. When combined with
            fundamentals and other analytical tools, the Index can be a helpful
            way to assess market sentiment.
          </Text>
        </Stack>
      </div>
    </>
  );
}
