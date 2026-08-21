# TMS API Versioning Policy

This document defines how we evolve the TMS API without breaking client integrations.

## 1. What counts as a Breaking Change?

A breaking change requires a new major version (e.g., V1 -> V2). These include:

- Removing a field from a JSON response.
- Renaming a field.
- Changing a status code (e.g., changing 200 OK to 201 Created).
- Tightening validation (e.g., making a field "Required" that used to be optional).
- Changing the default sort order of a list.

## 2. What counts as Additive (Non-Breaking)?

These changes can be added to the current version:

- Adding a new optional field.
- Adding a brand-new endpoint.
- Adding a new optional query parameter.

## 3. Sunset Window

When a new version (V-Next) ships, the previous version (V-Old) will continue to run for a **minimum of 6 months**. This ensures quarterly maintenance teams have time to migrate.

## 4. Communication

- **Headers:** `Deprecation`, `Sunset`, and `Link` headers will be present on all legacy responses from Day 1 of the new version.
- **Changelog:** Every version bump will include a `CHANGELOG.md` entry.
- **Direct Notification:** An email will be sent to all registered API key holders 3 months before a sunset date.

## 5. Skipping Versions

Clients are allowed to skip versions (e.g., migrating directly from V1 to V3). We do not force intermediate migrations.
