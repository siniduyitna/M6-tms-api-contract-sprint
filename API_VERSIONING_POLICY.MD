# TMS API Versioning and Breaking Change Policy

## 1. What Counts as a Breaking Change (Requires Major Version Bump)
Any change that forces an existing client integration to rewrite code or causes their system to fail is a breaking change. This includes:
*   **Field Modifications**: Removing an existing field or renaming a property key in the JSON payload.
*   **Response Alterations**: Changing an HTTP status code (e.g., switching from `200 OK` to `201 Created` for a fetch, or changing error codes).
*   **Behavioral Adjustments**: Changing the default sorting order of a list endpoint (e.g., shifting from `Title` to `Id`).
*   **Validation Rules**: Tightening input validation constraints (e.g., making a previously optional field `Required`, or lowering maximum characters).

## 2. What Counts as Additive / Non-Breaking (Safe for Current Version)
Changes that can be deployed safely without breaking backward compatibility include:
*   **New Fields**: Adding a new, optional field to a response body.
*   **New Components**: Adding an entirely new endpoint or resource route.
*   **Optional Inputs**: Adding a new, optional query string parameter with a safe default value.

## 3. Version Skipping
*   Clients are **not forced** to upgrade sequentially through every intermediate release. 
*   Direct migration from **V1 → V3** is fully supported, provided the client satisfies the contract requirements of the target version.

## 4. Sunset Window & Deprecation Lifecycle
Once a new major API version ships, the legacy version enters a strict deprecation lifecycle:
*   **6-Month Minimum Commitment**: The legacy version remains fully functional for a minimum of 6 months. This explicit window ensures rural training centers on restrictive quarterly maintenance schedules have ample time to test and migrate.
*   **Day-One Signaling**: The moment V2 launches, all V1 endpoints immediately start injecting `Deprecation: true`, `Sunset`, and `Link` headers on every response.

## 5. Ecosystem Communication
Every API deprecation triggers a mandatory 4-tier communication protocol:
1.  **Protocol Level**: Continuous signaling via standard HTTP headers (`Deprecation`, `Sunset`, `Link`).
2.  **Documentation Level**: A comprehensive technical breakdown published in the project `CHANGELOG.md`.
3.  **Direct Outreach**: A high-priority email notification broadcasted to every team holding an active API developer key.
4.  **Operational Alert**: A shared calendar invite sent to partner teams marking the exact V1 shutdown date.