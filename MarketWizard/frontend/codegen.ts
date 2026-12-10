import type { CodegenConfig } from '@graphql-codegen/cli';

const config: CodegenConfig = {
  schema: process.env.GRAPHQL_SCHEMA_URL ?? 'http://localhost:5400/graphql',
  documents: ['src/gql/**/*.graphql'],
  generates: {
    'src/gql/generated.ts': {
      plugins: ['typescript', 'typescript-operations', 'typed-document-node'],
      config: {
        scalars: {
          LocalDate: {
            input: 'string',
            output: 'string',
          },
        },
      },
    },
  },
};

export default config;
