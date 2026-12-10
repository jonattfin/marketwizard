export const dynamic = "force-dynamic";

async function forwardGraphQLRequest(request: Request) {
  const serverUrl = process.env.SERVER_HTTPS || process.env.SERVER_HTTP;
  if (!serverUrl) {
    throw new Error(
      "The SERVER_HTTPS or SERVER_HTTP environment variable is required.",
    );
  }

  const targetUrl = new URL("/graphql", serverUrl);
  const headers = new Headers();
  for (const name of ["content-type", "cookie", "authorization"]) {
    const value = request.headers.get(name);
    if (value) headers.set(name, value);
  }
  if (request.method === "GET") {
    targetUrl.search = new URL(request.url).search;
  }

  return fetch(targetUrl, {
    method: request.method,
    headers,
    body: request.method === "GET" ? undefined : await request.text(),
    cache: "no-store",
  });
}

export async function GET(request: Request) {
  return forwardGraphQLRequest(request);
}

export async function POST(request: Request) {
  return forwardGraphQLRequest(request);
}
