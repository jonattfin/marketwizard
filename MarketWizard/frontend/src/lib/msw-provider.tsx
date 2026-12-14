"use client";

import type { ReactNode } from "react";
import { useEffect, useState } from "react";

export function isMockModeEnabled() {
  return process.env.NEXT_PUBLIC_USE_MSW === "true";
}

export function MswProvider({ children }: { children: ReactNode }) {
  const [ready, setReady] = useState(!isMockModeEnabled());

  useEffect(() => {
    if (!isMockModeEnabled()) return;

    let active = true;
    void import("@/mocks/browser").then(({ mockWorker }) =>
      mockWorker
        .start({
          onUnhandledRequest: "bypass",
          serviceWorker: { url: "/mockServiceWorker.js" },
        })
        .then(() => {
          if (active) setReady(true);
        }),
    );

    return () => {
      active = false;
    };
  }, []);

  return ready ? children : null;
}
