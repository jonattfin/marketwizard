"use client";

import { useApolloClient, useMutation, useQuery } from "@apollo/client/react";
import {
  Box,
  Button,
  CloseButton,
  Drawer,
  Flex,
  Icon,
  Portal,
  Switch,
  Text,
  useDisclosure,
  VStack,
} from "@chakra-ui/react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { FaMoon, FaSun, FaUserCircle } from "react-icons/fa";
import { LuMenu } from "react-icons/lu";
import { toaster } from "@/components/ui/toaster";
import { LogoutDocument, SessionDocument } from "@/gql/generated";
import type { ThemeContextType } from "@/shared/context/theme-context";
import { Logo } from "@/shared/logo";
import GlobalSearch from "@/shared/global-search";

const navigationGroups = [
  {
    name: "Explore markets",
    links: [
      { name: "Investor sentiment", href: "/sentiment" },
      { name: "Maps", href: "/maps" },
      { name: "Lazy portfolios", href: "/lazy-portfolios" },
      { name: "ETFs", href: "/etfs" },
      { name: "Stocks", href: "/stocks" },
    ],
  },
  {
    name: "My workspace",
    links: [
      { name: "My Portfolios", href: "/portfolios" },
      { name: "Watchlist", href: "/watchlist" },
    ],
  },
];

const MenuLinks = ({
  isMobile = false,
  onNavigate,
}: {
  isMobile?: boolean;
  onNavigate?: () => void;
}) => {
  const pathname = usePathname();
  const session = useQuery(SessionDocument);
  const authenticated = session.data?.session.authenticated === true;
  const isActive = (href: string) =>
    href === "/" ? pathname === "/" : pathname.startsWith(href);
  const visibleNavigationGroups = navigationGroups.filter(
    (group) => group.name !== "My workspace" || authenticated,
  );

  return (
    <Flex
      direction={isMobile ? "column" : "row"}
      gap={isMobile ? 6 : 4}
      align={isMobile ? "stretch" : "center"}
    >
      {visibleNavigationGroups.map((group) =>
        isMobile ? (
          <VStack key={group.name} align="stretch" gap={3}>
            <Text fontWeight="bold">{group.name}</Text>
            {group.links.map((link) => (
              <Link
                key={link.href}
                href={link.href}
                onClick={onNavigate}
                style={{
                  display: "inline-flex",
                  borderRadius: "999px",
                  padding: "6px 8px",
                  fontSize: "14px",
                  fontWeight: isActive(link.href) ? 700 : 500,
                  color: isActive(link.href)
                    ? "var(--chakra-colors-orange-500)"
                    : "inherit",
                }}
              >
                {link.name}
              </Link>
            ))}
          </VStack>
        ) : (
          group.links.map((link) => (
            <Link
              key={link.href}
              href={link.href}
              onClick={onNavigate}
              style={{
                display: "inline-flex",
                alignItems: "center",
                borderRadius: "999px",
                padding: "6px 8px",
                fontSize: "14px",
                fontWeight: isActive(link.href) ? 700 : 500,
                color: isActive(link.href)
                  ? "var(--chakra-colors-orange-500)"
                  : "inherit",
                whiteSpace: "nowrap",
              }}
            >
              {link.name}
            </Link>
          ))
        ),
      )}
    </Flex>
  );
};

const AuthControl = () => {
  const apolloClient = useApolloClient();
  const session = useQuery(SessionDocument);
  const [logout] = useMutation(LogoutDocument);

  const signOut = async () => {
    try {
      await logout();
      await apolloClient.clearStore();
      await apolloClient.refetchQueries({ include: [SessionDocument] });
    } catch (error) {
      toaster.create({
        title: error instanceof Error ? error.message : "Unable to sign out.",
        type: "error",
      });
    }
  };

  if (session.data?.session.authenticated) {
    const email = session.data.session.email ?? "Profile";

    return (
      <Flex align="flex-end" direction="column" gap={1} minW={0}>
        <Button size="xs" variant="outline" onClick={signOut}>
          Sign out
        </Button>
        <Flex align="center" gap={2} minW={0}>
          <Icon as={FaUserCircle} role="img" aria-label={email} />
          <Box
            display={{ base: "none", md: "block" }}
            maxW="160px"
            overflow="hidden"
            textOverflow="ellipsis"
            title={email}
            whiteSpace="nowrap"
          >
            {email}
          </Box>
        </Flex>
      </Flex>
    );
  }

  return (
    <Button asChild size="xs" variant="outline">
      <Link href="/account">Sign in</Link>
    </Button>
  );
};

const MobileDrawer = () => {
  const { open, onOpen, onClose } = useDisclosure();

  return (
    <Drawer.Root
      open={open}
      onOpenChange={(details) => (details.open ? onOpen() : onClose())}
      size="full"
    >
      <Drawer.Trigger asChild>
        <Button variant="outline" size="sm" aria-label="Open navigation menu">
          <Icon color="orange.500">
            <LuMenu />
          </Icon>
        </Button>
      </Drawer.Trigger>
      <Portal>
        <Drawer.Backdrop />
        <Drawer.Positioner>
          <Drawer.Content>
            <Drawer.Header>
              <Drawer.Title>
                <Logo />
              </Drawer.Title>
            </Drawer.Header>
            <Drawer.Body>
              <MenuLinks isMobile onNavigate={onClose} />
            </Drawer.Body>
            <Drawer.CloseTrigger asChild>
              <CloseButton size="md" />
            </Drawer.CloseTrigger>
          </Drawer.Content>
        </Drawer.Positioner>
      </Portal>
    </Drawer.Root>
  );
};

export type HamburgerMenuType = {
  theme: string;
  setTheme: (theme: ThemeContextType) => void;
};

function HamburgerMenu({ theme, setTheme }: Readonly<HamburgerMenuType>) {
  const renderThemeSwitch = () => {
    return (
      <Switch.Root
        colorPalette="orange"
        checked={theme === "dark"}
        onCheckedChange={(e) => {
          setTheme(e.checked ? "dark" : "light");
        }}
      >
        <Switch.HiddenInput />
        <Switch.Control>
          <Switch.Thumb />
          <Switch.Indicator fallback={<Icon as={FaMoon} color="gray.400" />}>
            <Icon as={FaSun} color="yellow.400" />
          </Switch.Indicator>
        </Switch.Control>
      </Switch.Root>
    );
  };

  return (
    <div>
      <Flex align="center" gap={4}>
        {renderThemeSwitch()}

        {/* Mobile Drawer */}
        <Box display={{ base: "block", xl: "none" }}>
          <MobileDrawer />
        </Box>
      </Flex>
    </div>
  );
}

export type HeaderMenuType = {
  theme: string;
  setTheme: (theme: ThemeContextType) => void;
};

export default function Header({ theme, setTheme }: Readonly<HeaderMenuType>) {
  return (
    <Flex
      as="nav"
      align="center"
      justify="space-between"
      position="relative"
      gap={4}
      px={{ base: 3, xl: 4 }}
      py={3}
      borderWidth="1px"
      borderColor="border"
      borderRadius="2xl"
      bg="bg.panel"
    >
      <Box>
        <Logo />
      </Box>
      <Flex gap={4} align="center" justify="flex-end" minW={0}>
        <GlobalSearch />
        <Box display={{ base: "none", xl: "block" }}>
          <MenuLinks />
        </Box>
        <HamburgerMenu theme={theme} setTheme={setTheme} />
        <AuthControl />
      </Flex>
    </Flex>
  );
}
