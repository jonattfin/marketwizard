"use client";

import {
  Flex,
  FormatNumber,
  Icon,
  Splitter,
  Table,
  Tag,
  Text,
  useBreakpointValue,
} from "@chakra-ui/react";
import { SectorPerformanceDataType, SectorType } from "@/shared/types";
import Loading from "@/shared/loading";
import { drop, take } from "es-toolkit";
import { useContext } from "react";
import {
  LuActivity,
  LuAxis3D,
  LuBanknote,
  LuArchive,
  LuAtom,
  LuAperture,
  LuApple,
  LuAnvil,
  LuAntenna,
  LuAward,
  LuAmbulance,
  LuBolt,
} from "react-icons/lu";
import { CountryContext } from "@/shared/context/country-context";
import { lastUpdatedAt } from "@/shared/helpers";
import { CountryBadge } from "@/shared/country-badge";
import {
  DashboardCursorControls,
  DashboardCursorError,
  useDashboardCursor,
} from "./table-pagination";

const useSectorPerformance = () => {
  const countries = useContext(CountryContext);

  return useDashboardCursor<SectorPerformanceDataType["items"][number]>(
    "sectorPerformance",
    countries,
  );
};

const SectorPerformanceTable = () => {
  const pagination = useSectorPerformance();
  const { isPending, error, data } = pagination;

  const orientation = useBreakpointValue<"horizontal" | "vertical">({
    base: "vertical",
    md: "horizontal",
  });

  const minH = orientation === "horizontal" ? 60 : 700;

  const items = data?.nodes ?? [];
  const midpoint = Math.ceil(items.length / 2);
  const arrays = {
    leftArray: take(items, midpoint),
    rightArray: drop(items, midpoint),
  };

  if (isPending) return <Loading />;
  if (error && !data)
    return (
      <DashboardCursorError
        {...pagination}
        message="Unable to load sector performance. Please try again later."
      />
    );

  return (
    <>
      {error && (
        <Text role="status">
          Could not refresh sector performance; showing the last available data.
        </Text>
      )}
      <Flex gap="4" justify={"space-evenly"}>
        <Splitter.Root
          panels={[{ id: "a" }, { id: "b" }]}
          orientation={orientation}
          minH={minH}
        >
          <Splitter.Panel id="a">
            <SectorPerformance items={arrays.leftArray} date={data?.date} />
          </Splitter.Panel>
          <Splitter.ResizeTrigger id="a:b" />
          <Splitter.Panel id="b">
            <SectorPerformance items={arrays.rightArray} date={data?.date} />
          </Splitter.Panel>
        </Splitter.Root>
      </Flex>
      {lastUpdatedAt(data?.date)}
      <DashboardCursorControls
        {...pagination}
        hasNextPage={data?.pageInfo.hasNextPage ?? false}
      />
    </>
  );
};

const SectorPerformance = ({ items }: SectorPerformanceDataType) => {
  return (
    <Table.Root>
      <Table.Header>
        <Table.Row>
          <Table.ColumnHeader>Sector</Table.ColumnHeader>
          <Table.ColumnHeader textAlign="end">Change</Table.ColumnHeader>
        </Table.Row>
      </Table.Header>
      <Table.Body>
        {items.map((item) => (
          <Table.Row key={`${item.country}:${item.type}`}>
            <Table.Cell>
              <Icon fontSize="lg" color="fg.subtle">
                {renderSectorIcon(item.type)}
              </Icon>
              {` ${item.type}`}
              <CountryBadge country={item.country} />
            </Table.Cell>
            <Table.Cell textAlign="end">
              <Tag.Root
                size="md"
                variant={"subtle"}
                colorPalette={item.change > 0 ? "green" : "orange"}
              >
                <Tag.Label>
                  <FormatNumber
                    value={item.change}
                    style="percent"
                    maximumFractionDigits={2}
                    minimumFractionDigits={2}
                  />
                </Tag.Label>
              </Tag.Root>
            </Table.Cell>
          </Table.Row>
        ))}
      </Table.Body>
    </Table.Root>
  );
};

const iconsMap = {
  [SectorType.Telecom]: <LuAntenna />,
  [SectorType.Energy]: <LuBanknote />,
  [SectorType.Financials]: <LuAxis3D />,
  [SectorType.Industrials]: <LuArchive />,
  [SectorType.Materials]: <LuAtom />,
  [SectorType.Utilities]: <LuAperture />,
  [SectorType.BasicMaterials]: <LuAnvil />,
  [SectorType.ConsumerGoods]: <LuActivity />,
  [SectorType.HealthCare]: <LuAmbulance />,
  [SectorType.ConsumerServices]: <LuAward />,
  [SectorType.CustomerStaples]: <LuApple />,
  [SectorType.Technology]: <LuBolt />,
};

function renderSectorIcon(sector: SectorType) {
  return iconsMap[sector] ?? <div>&nbsp;</div>;
}

export default SectorPerformanceTable;
