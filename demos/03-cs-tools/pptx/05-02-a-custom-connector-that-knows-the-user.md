---
slide: "05-02"
topic: 05-rest-api
title: "A custom connector that knows the user"
subtitle: "Two app registrations and Microsoft Entra ID sign-in"
layout: diagram
media-source: existing
media-file: labs/03-cs-tools/05-rest-api/_images/identity-chain-sequence.svg
order: 15
source: demos/03-cs-tools/05-rest-api/readme.md
---

# A custom connector that knows the user

## Content

- One registration is the **API** and exposes a scope
- One registration is the **connector** and holds the client secret
- The user signs in once and every call carries **their token**
- The API checks the **audience** before it answers
- Set **Enable on-behalf-of login** for automatic connections

## Speaker Notes

Most internal APIs should know which user is calling. A custom connector can hold a full OAuth 2.0 configuration with Microsoft Entra ID as the identity provider, so the agent never stores a shared key.

The two registrations: the API registration exposes a delegated permission. The connector registration holds the client secret, requests that scope and lists the connector's redirect URL as a web redirect URI. On the Security tab you enter its client ID and secret, the API's resource URL and the scope.

At runtime: the user signs in once to the connector, Entra ID issues a token for the API's scope, and the API validates the audience before it returns data, as the sequence shows.

Automatic connections: Learn notes that for automatic connection creation with Entra ID you set Enable on-behalf-of login to true in the connector's Security section.
