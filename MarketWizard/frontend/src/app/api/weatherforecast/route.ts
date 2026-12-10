export const dynamic = 'force-dynamic';

export async function GET() {
  const serverUrl = process.env.SERVER_HTTP;
  if (!serverUrl) {
    throw new Error('The SERVER_HTTP environment variable is required.');
  }

  return fetch(new URL('/api/weatherforecast', serverUrl), {
    cache: 'no-store',
  });
}
