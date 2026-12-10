export const dynamic = 'force-dynamic';

async function forwardGraphQLRequest(request: Request) {
  const serverUrl = process.env.SERVER_HTTP;
  if (!serverUrl) {
    throw new Error('The SERVER_HTTP environment variable is required.');
  }

  const targetUrl = new URL('/graphql', serverUrl);
  if (request.method === 'GET') {
    targetUrl.search = new URL(request.url).search;
  }

  return fetch(targetUrl, {
    method: request.method,
    headers: {
      'content-type': request.headers.get('content-type') ?? 'application/json',
    },
    body: request.method === 'GET' ? undefined : await request.text(),
    cache: 'no-store',
  });
}

export async function GET(request: Request) {
  return forwardGraphQLRequest(request);
}

export async function POST(request: Request) {
  return forwardGraphQLRequest(request);
}
