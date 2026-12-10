import type { CodegenConfig } from "@graphql-codegen/cli";

const config: CodegenConfig = {
  schema: process.env.GRAPHQL_SCHEMA_URL ?? "http://localhost:5329/graphql",
  documents: ["src/gql/operations/**/*.graphql"],
  generates: {
    "src/gql/generated.ts": {
      plugins: ["typescript", "typescript-operations", "typed-document-node"],
      config: {
        scalars: {
          DateTime: { input: "string", output: "string" },
          Decimal: { input: "number", output: "number" },
          Long: { input: "number", output: "number" },
          UUID: { input: "string", output: "string" },
          LocalDate: { input: "string", output: "string" },
        },
      },
    },
  },
};

export default config;
