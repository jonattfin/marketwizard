"use client";

import {
  Box,
  Button,
  CloseButton,
  Drawer,
  Flex,
  Icon,
  Menu,
  Portal,
  Switch,
  Text,
  useDisclosure,
  VStack,
} from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import Link from "next/link";
import { FaMoon, FaSun, FaUserCircle } from "react-icons/fa";
import { LuChevronDown, LuMenu } from "react-icons/lu";
import { toaster } from "@/components/ui/toaster";
import type { ThemeContextType } from "@/shared/context/theme-context";
import { getSession, logoutAccount } from "@/shared/graphql";
import { Logo } from "@/shared/logo";
import { queryClient } from "@/shared/queryClient";

const navigationGroups = [
  {
    name: "Explore markets",
    links: [
      { name: "Investor sentiment", href: "/sentiment" },
      { name: "Maps", href: "/maps" },
      { name: "ETFs", href: "/etfs" },
    ],
  },
  {
    name: "Portfolios & watchlist",
    links: [
      { name: "Lazy Portfolios", href: "/lazy-portfolios" },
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
  return (
    <Flex
      direction={isMobile ? "column" : "row"}
      gap={isMobile ? 6 : 4}
      align={isMobile ? "stretch" : "center"}
    >
      <Link href="/" onClick={onNavigate}>
        Home
      </Link>
      {navigationGroups.map((group) =>
        isMobile ? (
          <VStack key={group.name} align="stretch" gap={3}>
            <Text fontWeight="bold">{group.name}</Text>
            {group.links.map((link) => (
              <Link key={link.href} href={link.href} onClick={onNavigate}>
                {link.name}
              </Link>
            ))}
          </VStack>
        ) : (
          <Menu.Root key={group.name}>
            <Menu.Trigger asChild>
              <Button variant="ghost">
                {group.name}
                <LuChevronDown />
              </Button>
            </Menu.Trigger>
            <Portal>
              <Menu.Positioner>
                <Menu.Content>
                  {group.links.map((link) => (
                    <Menu.Item key={link.href} value={link.href} asChild>
                      <Link href={link.href}>{link.name}</Link>
                    </Menu.Item>
                  ))}
                </Menu.Content>
              </Menu.Positioner>
            </Portal>
          </Menu.Root>
        ),
      )}
    </Flex>
  );
};

const AuthControl = () => {
  const session = useQuery({
    queryKey: ["session"],
    queryFn: getSession,
  });

  const signOut = async () => {
    try {
      await logoutAccount();
      queryClient.removeQueries({ queryKey: ["watchlists"] });
      queryClient.removeQueries({ queryKey: ["portfolios"] });
      await queryClient.invalidateQueries({ queryKey: ["session"] });
    } catch (error) {
      toaster.create({
        title: error instanceof Error ? error.message : "Unable to sign out.",
        type: "error",
      });
    }
  };

  if (session.data?.authenticated) {
    const email = session.data.email ?? "Profile";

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
          <Icon color="blue.600">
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
      display="grid"
      gridTemplateColumns={{ base: "1fr auto", xl: "1fr auto 1fr" }}
      gap={4}
    >
      <Box>
        <Logo />
      </Box>
      <Box display={{ base: "none", xl: "block" }}>
        <MenuLinks />
      </Box>
      <Flex gap={4} align="center" justify="flex-end">
        <HamburgerMenu theme={theme} setTheme={setTheme} />
        <AuthControl />
      </Flex>
    </Flex>
  );
}
