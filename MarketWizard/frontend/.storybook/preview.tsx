import { Box, Theme } from "@chakra-ui/react";
import type { Preview } from "@storybook/nextjs-vite";
import { mswLoader } from "msw-storybook-addon/csf3";
// @ts-expect-error
import { Provider } from "@/components/ui/provider";
import { ApolloProviderWrapper } from "@/lib/apollo-provider";

const preview: Preview = {
  parameters: {
    controls: {
      matchers: {
        color: /(background|color)$/i,
        date: /Date$/i,
      },
    },

    a11y: {
      // 'todo' - show a11y violations in the test UI only
      // 'error' - fail CI on a11y violations
      // 'off' - skip a11y checks entirely
      test: "todo",
    },
  },
  // Provide the MSW addon loader globally
  loaders: [mswLoader()],
  decorators: [
    (Story) => {
      return (
        <Provider>
          <ApolloProviderWrapper>
            <Theme appearance={"light"}>
              <Box padding="50px">
                <Story />
              </Box>
            </Theme>
          </ApolloProviderWrapper>
        </Provider>
      );
    },
  ],
};

export default preview;
