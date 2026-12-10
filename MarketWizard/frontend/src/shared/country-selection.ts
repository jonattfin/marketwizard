export function updateCountries(countries: string[], countryCode: string, checked: boolean) {
  if (checked) {
    return countries.includes(countryCode) ? countries : [...countries, countryCode];
  }
  if (countries.length === 1 && countries[0] === countryCode) return countries;
  return countries.filter((country) => country !== countryCode);
}