# TMS API Versioning Policy

## 1. Breaking Changes (Requires Major Version Bump)
Any change that forces a client to update their codebase or breaks existing integrations:
*   Removing or renaming JSON payload properties/fields.
*   Changing HTTP status codes or error structure formats.
*   Modifying default collection sort orders (e.g., swapping default sort from Title to Id).
*   Tightening input validation rules (e.g., making an optional field mandatory).

## 2. Additive Changes (Non-Breaking / Safe for Current Version)
Changes deployed safely within the current major version without disrupting clients:
*   Adding new optional fields to a response body.
*   Introducing completely new API resource routes/endpoints.
*   Adding new optional query string parameters with safe defaults.

## 3. Alternative Versioning (Escape Hatch)
*   **Primary Mechanism**: URL-segment versioning (`/api/v1/...`) is the standard layout. It provides direct visibility during active incident response and debugging.
*   **Header Alternative**: For partner-by-partner opt-in (e.g., mobile clients with heavy CDN caching), the API supports versioning via the `X-Api-Version: 2.0` header on unversioned paths. This is an exception, not the default.

## 4. Sunset Window
*   Legacy major versions (e.g., V1) enter a strict **6-month minimum sunset window** the moment a new major version (V2) ships. 
*   This timeline guarantees that rural training centers on restrictive quarterly IT maintenance intervals can transition safely without production downtime.

## 5. Communication Protocol
Every major deprecation cycle triggers a mandatory 4-layer notification flow:
1.  **Protocol-Level**: Injection of `Deprecation: true`, `Sunset`, and `Link` headers into all legacy responses from day one.
2.  **Documentation**: Full migration guides published inside the project `CHANGELOG.md`.
3.  **Direct Outreach**: High-priority email broadcasts sent to all registered API developer key holders.
4.  **Operational Sync**: Shared calendar invites distributed to key external teams marking the absolute shutdown date.

 6. Version Skipping
   Clients are **not forced** to upgrade incrementally through every single major version. 
*   Direct contract migrations (e.g., migrating straight from **V1 → V3**) are fully permitted.