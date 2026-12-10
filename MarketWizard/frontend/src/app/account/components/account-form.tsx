"use client";

import { useApolloClient, useMutation } from "@apollo/client/react";
import { Button, Heading, Input, Stack, Text } from "@chakra-ui/react";
import { useRouter } from "next/navigation";
import type { FormEvent } from "react";
import { useState } from "react";
import {
  LoginDocument,
  RegisterDocument,
  SessionDocument,
} from "@/gql/generated";

type AccountFormProps = {
  returnTo: string;
};

export default function AccountForm({ returnTo }: Readonly<AccountFormProps>) {
  const router = useRouter();
  const [isRegistering, setIsRegistering] = useState(false);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string>();
  const [isSubmitting, setIsSubmitting] = useState(false);
  const apolloClient = useApolloClient();
  const [login] = useMutation(LoginDocument);
  const [register] = useMutation(RegisterDocument);

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError(undefined);
    setIsSubmitting(true);

    try {
      await (isRegistering ? register : login)({
        variables: { email, password },
      });
      await apolloClient.clearStore();
      await apolloClient.refetchQueries({ include: [SessionDocument] });
      router.replace(returnTo);
    } catch (requestError) {
      setError(
        requestError instanceof Error
          ? requestError.message
          : "Unable to authenticate. Please try again.",
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <Stack maxW="md" mx="auto" gap="5" py="10">
      <Heading size="lg">
        {isRegistering ? "Create your account" : "Sign in"}
      </Heading>
      <form onSubmit={submit}>
        <Stack gap="4">
          <Input
            aria-label="Email"
            type="email"
            autoComplete="email"
            required
            maxLength={254}
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            placeholder="Email address"
          />
          <Input
            aria-label="Password"
            type="password"
            autoComplete={isRegistering ? "new-password" : "current-password"}
            required
            minLength={isRegistering ? 12 : 1}
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            placeholder={
              isRegistering ? "Password (at least 12 characters)" : "Password"
            }
          />
          {error ? (
            <Text color="red.500" role="alert">
              {error}
            </Text>
          ) : null}
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting
              ? "Please wait..."
              : isRegistering
                ? "Create account"
                : "Sign in"}
          </Button>
          <Button
            type="button"
            variant="outline"
            onClick={() => {
              setError(undefined);
              setIsRegistering((current) => !current);
            }}
          >
            {isRegistering ? "I already have an account" : "Create an account"}
          </Button>
        </Stack>
      </form>
    </Stack>
  );
}
