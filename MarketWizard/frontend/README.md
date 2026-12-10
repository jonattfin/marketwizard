This is a [Next.js](https://nextjs.org) project bootstrapped with [`create-next-app`](https://nextjs.org/docs/app/api-reference/cli/create-next-app). The frontend uses pnpm (`packageManager` in `package.json` and `pnpm-lock.yaml`); use pnpm for installs and scripts.

## Getting Started

First, run the development server:

```bash
npm run dev
# or
yarn dev
# or
pnpm install
pnpm dev
# or
bun dev
```

Open [http://localhost:3000](http://localhost:3000) with your browser to see the result.

GraphQL queries and mutations use Apollo Client through the same-origin `/api/graphql` route. The route forwards requests and authentication cookies to the backend; set `SERVER_HTTPS` or `SERVER_HTTP` to the backend origin (for example, `http://localhost:5329`) when running the frontend separately. Aspire supplies the backend reference when running the full application. Endpoints without a corresponding GraphQL operation continue to use REST.

GraphQL documents and operation types are generated from the backend schema with `pnpm codegen`. The command expects the backend at `http://localhost:5329/graphql` by default; set `GRAPHQL_SCHEMA_URL` to use another schema endpoint. Operations live under `src/gql/operations/`, and generated Apollo `TypedDocumentNode`s are written to `src/gql/generated.ts`.

The UI also subscribes to market data refresh notifications over WebSockets. Set `NEXT_PUBLIC_GRAPHQL_WS_URL` to the backend's WebSocket URL (for example, `ws://localhost:5329/graphql`); use `wss://` for HTTPS pages. Without it, the client tries the same-origin `/graphql` rewrite. Notifications refresh indices and all country-filtered news queries; backend news caching can delay fresh news for up to five minutes. Reconnecting refreshes both datasets to catch up on missed notifications.

## Lazy portfolio historical MVP

Set `TIINGO_API_TOKEN` in the frontend server environment to enable historical performance (for local development, use an uncommitted `.env.local` file). The key is used only by the server-side `/api/portfolio-history` route. The route requests up to ten years of daily Tiingo adjusted closes and caches provider responses for one hour. See [Tiingo's EOD API documentation](https://www.tiingo.com/documentation/end-of-day).

The performance chart starts at $100 and uses the holdings' normalized weights, common trading dates, and annual calendar-year rebalancing. Return periods and the correlation heatmap use actual adjusted ETF prices; periods without sufficient history are shown as unavailable. Adjusted closes account for dividends and splits. This MVP includes actual ETF history only—no proxy backfills—and does not model taxes. The portfolio list's seeded summary metrics remain illustrative sample data. Review Tiingo's current storage, display, and redistribution terms for your plan before publishing this data publicly.

## Testing

Run `pnpm test` for the Node-based Vitest suite, or `pnpm test:coverage` for V8 coverage. Coverage includes application TypeScript under `src`, including untested files, but excludes tests and Storybook stories. Reports are printed to the terminal and written to `coverage/` as HTML and LCOV. These tests do not exercise browser interactions, Storybook stories, or a live backend.

You can start editing the page by modifying `app/page.tsx`. The page auto-updates as you edit the file.

This project uses [`next/font`](https://nextjs.org/docs/app/building-your-application/optimizing/fonts) to automatically optimize and load [Geist](https://vercel.com/font), a new font family for Vercel.

## Learn More

To learn more about Next.js, take a look at the following resources:

- [Next.js Documentation](https://nextjs.org/docs) - learn about Next.js features and API.
- [Learn Next.js](https://nextjs.org/learn) - an interactive Next.js tutorial.

You can check out [the Next.js GitHub repository](https://github.com/vercel/next.js) - your feedback and contributions are welcome!

## Deploy on Vercel

The easiest way to deploy your Next.js app is to use the [Vercel Platform](https://vercel.com/new?utm_medium=default-template&filter=next.js&utm_source=create-next-app&utm_campaign=create-next-app-readme) from the creators of Next.js.

Check out our [Next.js deployment documentation](https://nextjs.org/docs/app/building-your-application/deploying) for more details.
