"use client";

import { useLazyQuery } from "@apollo/client/react";
import {
  Box,
  Button,
  Flex,
  Icon,
  Input,
  Text,
  VStack,
} from "@chakra-ui/react";
import { useRouter } from "next/navigation";
import { useEffect, useRef, useState, type KeyboardEvent as ReactKeyboardEvent } from "react";
import { FaSearch } from "react-icons/fa";
import { LuX } from "react-icons/lu";
import { GlobalSearchDocument } from "@/gql/generated";

export default function GlobalSearch() {
  const router = useRouter();
  const inputRef = useRef<HTMLInputElement>(null);
  const [query, setQuery] = useState("");
  const [open, setOpen] = useState(false);
  const [selectedIndex, setSelectedIndex] = useState(-1);
  const [runSearch, search] = useLazyQuery(GlobalSearchDocument);

  useEffect(() => {
    const handleShortcut = (event: KeyboardEvent) => {
      if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "k") {
        event.preventDefault();
        setOpen(true);
        window.setTimeout(() => inputRef.current?.focus(), 0);
      }
      if (event.key === "Escape") {
        setOpen(false);
      }
    };

    window.addEventListener("keydown", handleShortcut);
    return () => window.removeEventListener("keydown", handleShortcut);
  }, []);

  useEffect(() => {
    const term = query.trim();
    setSelectedIndex(-1);

    if (!open || term.length === 0) {
      return;
    }

    const timeout = window.setTimeout(() => {
      void runSearch({ variables: { search: term.slice(0, 100), limit: 12 } });
    }, 250);

    return () => window.clearTimeout(timeout);
  }, [open, query, runSearch]);

  const groups = search.data?.globalSearch.groups ?? [];
  const items = groups.flatMap((group) => group.items);

  const openResult = (href: string) => {
    setOpen(false);
    setQuery("");
    router.push(href);
  };

  const handleKeyDown = (event: ReactKeyboardEvent<HTMLInputElement>) => {
    if (event.key === "ArrowDown") {
      event.preventDefault();
      setSelectedIndex((index) => (items.length === 0 ? -1 : (index + 1) % items.length));
    } else if (event.key === "ArrowUp") {
      event.preventDefault();
      setSelectedIndex((index) =>
        items.length === 0 ? -1 : (index <= 0 ? items.length - 1 : index - 1),
      );
    } else if (event.key === "Enter") {
      event.preventDefault();
      if (selectedIndex >= 0 && items[selectedIndex]) {
        openResult(items[selectedIndex].href);
      } else if (query.trim()) {
        router.push(`/search?q=${encodeURIComponent(query.trim())}`);
        setOpen(false);
      }
    }
  };

  return (
    <Box position="relative" width={{ base: "36px", md: "min(360px, 30vw)" }}>
      <Button
        aria-label="Open global search"
        variant="outline"
        size="sm"
        width={{ base: "36px", md: "100%" }}
        justifyContent={{ base: "center", md: "flex-start" }}
        onClick={() => {
          setOpen(true);
          window.setTimeout(() => inputRef.current?.focus(), 0);
        }}
      >
        <Icon as={FaSearch} />
        <Text display={{ base: "none", md: "block" }} color="fg.muted" fontWeight="normal">
          Search stocks, ETFs, portfolios...
        </Text>
      </Button>

      {open && (
        <>
          <Box
            display={{ base: "block", md: "none" }}
            position="fixed"
            inset="0"
            bg="blackAlpha.500"
            zIndex="40"
            onClick={() => setOpen(false)}
          />
          <Box
            role="dialog"
            aria-label="Global search"
            position={{ base: "fixed", md: "absolute" }}
            inset={{ base: "12px", md: "auto" }}
            top={{ base: "12px", md: "44px" }}
            left={{ base: "12px", md: "0" }}
            right={{ base: "12px", md: "auto" }}
            width={{ base: "auto", md: "min(560px, 70vw)" }}
            maxH={{ base: "calc(100vh - 24px)", md: "480px" }}
            overflowY="auto"
            zIndex="50"
            borderWidth="1px"
            borderColor="border"
            borderRadius="xl"
            bg="bg.panel"
            boxShadow="lg"
          >
            <Flex p="3" gap="2" borderBottomWidth="1px" borderColor="border">
              <Icon as={FaSearch} mt="10px" color="fg.muted" />
              <Input
                ref={inputRef}
                aria-label="Search all market data"
                placeholder="Search stocks, ETFs, portfolios..."
                value={query}
                onChange={(event) => setQuery(event.target.value)}
                onKeyDown={handleKeyDown}
                variant="flushed"
                autoFocus
                maxLength={100}
              />
              <Button
                aria-label="Close search"
                variant="ghost"
                size="sm"
                onClick={() => setOpen(false)}
              >
                <Icon as={LuX} />
              </Button>
            </Flex>

            {search.loading && (
              <Text p="4" color="fg.muted">Searching...</Text>
            )}
            {search.error && (
              <Text p="4" color="red.500">Search is temporarily unavailable.</Text>
            )}
            {!search.loading && !search.error && query.trim() && items.length === 0 && (
              <Text p="4" color="fg.muted">
                No results found for "{query.trim()}".
              </Text>
            )}

            <VStack align="stretch" gap="1" p="2">
              {groups.map((group) => (
                <Box key={group.type}>
                  <Text px="2" py="1" fontSize="xs" fontWeight="bold" color="fg.muted">
                    {group.label}
                  </Text>
                  {group.items.map((item) => {
                    const itemIndex = items.findIndex(
                      (candidate) => candidate.type === item.type && candidate.id === item.id,
                    );
                    return (
                      <Button
                        key={`${item.type}-${item.id}`}
                        variant="ghost"
                        width="100%"
                        height="auto"
                        minH="56px"
                        justifyContent="flex-start"
                        px="3"
                        py="2"
                        bg={selectedIndex === itemIndex ? "orange.subtle" : undefined}
                        onMouseEnter={() => setSelectedIndex(itemIndex)}
                        onClick={() => openResult(item.href)}
                      >
                        <Box textAlign="left" minW="0">
                          <Flex align="baseline" gap="2">
                            {item.symbol && (
                              <Text fontWeight="bold">{item.symbol}</Text>
                            )}
                            <Text overflow="hidden" textOverflow="ellipsis" whiteSpace="nowrap">
                              {item.title}
                            </Text>
                          </Flex>
                          {item.subtitle && (
                            <Text fontSize="sm" color="fg.muted" overflow="hidden" textOverflow="ellipsis">
                              {item.subtitle}
                            </Text>
                          )}
                        </Box>
                      </Button>
                    );
                  })}
                </Box>
              ))}
            </VStack>
          </Box>
        </>
      )}
    </Box>
  );
}
