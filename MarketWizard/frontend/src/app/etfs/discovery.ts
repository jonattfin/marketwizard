import type { EtfByIdItemType, EtfThemeType } from "@/shared/types";

function matches(query: string, values: (string | number | undefined)[]) {
  const term = query.trim().toLocaleLowerCase();
  return values.some((value) =>
    String(value ?? "")
      .toLocaleLowerCase()
      .includes(term),
  );
}

export function filterThemes(themes: EtfThemeType[], query: string) {
  return themes.filter((theme) => matches(query, [theme.name, theme.theme]));
}

export function filterFunds(funds: EtfByIdItemType[], query: string) {
  return funds.filter((fund) =>
    matches(query, [
      fund.name,
      fund.isin,
      fund.fundDomicile,
      fund.useOfProfits,
      fund.replicationMethod,
    ]),
  );
}
