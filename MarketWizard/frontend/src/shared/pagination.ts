export function paginate<T>(items: T[], page: number, pageSize: number) {
  const currentPage = Math.min(Math.max(1, page), Math.max(1, Math.ceil(items.length / pageSize)));
  return {
    currentPage,
    items: items.slice((currentPage - 1) * pageSize, currentPage * pageSize),
  };
}