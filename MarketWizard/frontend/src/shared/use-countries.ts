import { useState } from "react";
import { COUNTRY_CODES } from "@/shared/helpers";
import { updateCountries } from "@/shared/country-selection";

export const useCountries = () => {
  const [countries, setCountries] = useState<string[]>(COUNTRY_CODES);

  const onCountryChanged = (countryCode: string, checked: boolean) => {
    setCountries((current) => updateCountries(current, countryCode, checked));
  };

  return { countries, onCountryChanged };
};
