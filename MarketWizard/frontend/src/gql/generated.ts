import { TypedDocumentNode as DocumentNode } from '@graphql-typed-document-node/core';
export type Maybe<T> = T | null;
export type InputMaybe<T> = Maybe<T>;
export type Exact<T extends { [key: string]: unknown }> = { [K in keyof T]: T[K] };
export type MakeOptional<T, K extends keyof T> = Omit<T, K> & { [SubKey in K]?: Maybe<T[SubKey]> };
export type MakeMaybe<T, K extends keyof T> = Omit<T, K> & { [SubKey in K]: Maybe<T[SubKey]> };
export type MakeEmpty<T extends { [key: string]: unknown }, K extends keyof T> = { [_ in K]?: never };
export type Incremental<T> = T | { [P in keyof T]?: P extends ' $fragmentName' | '__typename' ? T[P] : never };
/** All built-in and custom scalars, mapped to their actual values */
export type Scalars = {
  ID: { input: string; output: string; }
  String: { input: string; output: string; }
  Boolean: { input: boolean; output: boolean; }
  Int: { input: number; output: number; }
  Float: { input: number; output: number; }
  LocalDate: { input: string; output: string; }
};

export type WeatherForecast = {
  __typename?: 'WeatherForecast';
  date: Scalars['LocalDate']['output'];
  summary: Scalars['String']['output'];
  temperatureC: Scalars['Int']['output'];
  temperatureF: Scalars['Int']['output'];
};

export type WeatherMutations = {
  __typename?: 'WeatherMutations';
  generateWeatherForecast: Array<WeatherForecast>;
};

export type WeatherQueries = {
  __typename?: 'WeatherQueries';
  weatherForecast: Array<WeatherForecast>;
};

export type WeatherForecastQueryVariables = Exact<{ [key: string]: never; }>;


export type WeatherForecastQuery = { __typename?: 'WeatherQueries', weatherForecast: Array<{ __typename?: 'WeatherForecast', date: string, temperatureC: number, temperatureF: number, summary: string }> };

export type GenerateWeatherForecastMutationVariables = Exact<{ [key: string]: never; }>;


export type GenerateWeatherForecastMutation = { __typename?: 'WeatherMutations', generateWeatherForecast: Array<{ __typename?: 'WeatherForecast', date: string, temperatureC: number, temperatureF: number, summary: string }> };


export const WeatherForecastDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"WeatherForecast"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"weatherForecast"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"temperatureC"}},{"kind":"Field","name":{"kind":"Name","value":"temperatureF"}},{"kind":"Field","name":{"kind":"Name","value":"summary"}}]}}]}}]} as unknown as DocumentNode<WeatherForecastQuery, WeatherForecastQueryVariables>;
export const GenerateWeatherForecastDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"GenerateWeatherForecast"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"generateWeatherForecast"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"temperatureC"}},{"kind":"Field","name":{"kind":"Name","value":"temperatureF"}},{"kind":"Field","name":{"kind":"Name","value":"summary"}}]}}]}}]} as unknown as DocumentNode<GenerateWeatherForecastMutation, GenerateWeatherForecastMutationVariables>;