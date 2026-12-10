import type { Metadata } from 'next';
import { ApolloProviderWrapper } from '@/lib/apollo-provider';
import '../index.css';
import '../App.css';

export const metadata: Metadata = {
  title: 'MarketWizard',
  description: 'Weather forecast GraphQL demo',
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body>
        <ApolloProviderWrapper>{children}</ApolloProviderWrapper>
      </body>
    </html>
  );
}
