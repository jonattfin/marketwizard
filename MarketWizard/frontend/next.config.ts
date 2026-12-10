import type { NextConfig } from 'next';

const apiTarget = process.env.SERVER_HTTPS || process.env.SERVER_HTTP;

const nextConfig: NextConfig = {
  output: 'standalone',
  async rewrites() {
    if (!apiTarget) {
      return [];
    }

    return [
      {
        source: '/graphql',
        destination: `${apiTarget}/graphql`,
      },
    ];
  },
};

export default nextConfig;
