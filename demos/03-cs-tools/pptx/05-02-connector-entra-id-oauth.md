---
slide: "05-02"
topic: 05-rest-api
title: "Custom Connector with Microsoft Entra ID"
subtitle: "Two app registrations and OAuth 2.0"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/05-02-connector-entra-id-oauth.svg
order: 14
source: demos/03-cs-tools/05-rest-api/readme.md
---

# Custom Connector with Microsoft Entra ID

## Content

- One registration is the **API** and exposes a scope
- One registration is the **connector** and holds the client secret
- The user signs in **once**; every call carries their token
- The API checks the **audience** before it answers

## Speaker Notes

Most internal APIs should know which user is calling. A custom connector can hold a full OAuth 2.0 configuration with Microsoft Entra ID as the identity provider, so the agent never stores a shared key.

The two registrations: the API registration exposes a delegated permission. The connector registration holds the client secret, requests that scope and lists the connector's redirect URL as a web redirect URI. On the Security tab you enter its client ID and secret, the API's resource URL and the scope.

At runtime the user signs in once to the connector, Entra ID issues a token for the API's scope, and the API validates the audience before it returns data. For automatic connection creation with Entra ID, set Enable on-behalf-of login to true in the connector's Security section.
