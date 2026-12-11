import { useQuery } from "@apollo/client/react";
import { ResponsiveTreeMap } from "@nivo/treemap";
import { useContext, useMemo } from "react";
import { MapPerformanceDocument } from "@/gql/generated";
import { normalizeSector } from "@/shared/api-data";
import { CountryContext } from "@/shared/context/country-context";
import Loading from "@/shared/loading";
import { useNivoTheme } from "@/shared/nivoTheme";
import type { TreeMapType } from "@/shared/types";

export type MarketTreemapType = {
  height?: number;
};

const useTreeMap = () => {
  const query = useQuery(MapPerformanceDocument);
  const data = query.data?.mapPerformance.map((item) => ({
    ...item,
    sector: normalizeSector(item.sector),
  }));
  return { ...query, data };
};

export const MarketTreemap = ({ height = 800 }: MarketTreemapType) => {
  const nivoTheme = useNivoTheme();
  const { loading, error, data } = useTreeMap();
  const countries = useContext(CountryContext);

  const mapData = useMemo(
    () => transformData(data, countries),
    [data, countries],
  );

  if (loading && !data) return <Loading />;
  if (error) return `Page ${error}`;

  return (
    <div style={{ height }}>
      <ResponsiveTreeMap /* or TreeMap for fixed dimensions */
        data={mapData}
        identity="name"
        theme={nivoTheme}
        value="loc"
        valueFormat=".02s"
        margin={{ top: 10, right: 10, bottom: 10, left: 10 }}
        labelSkipSize={12}
        labelTextColor={{ from: "color", modifiers: [["darker", 1.2]] }}
        parentLabelPosition="top"
        parentLabelTextColor={{ from: "color", modifiers: [["darker", 2]] }}
        borderColor={{ from: "color", modifiers: [["darker", 0.1]] }}
      />
    </div>
  );
};

function transformData(data: TreeMapType[] | undefined, countries: string[]) {
  const children = data?.map((d) => {
    return {
      name: d.sector,
      children: d.companies.map((c) => ({
        name: c.company,
        loc: c.change,
      })),
    };
  });

  return {
    name: countries.join(", "),
    children,
  };
}
