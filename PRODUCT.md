# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

Primary audience: the teachers who grade the course project. They open each module, check that the use cases (`CU-<MÓDULO>-<NN>` in `docs/casos-de-uso.md`) work, and judge how clear and finished it feels.

Intended operators once it serves a real business: the staff roles in `docs/casos-de-uso.md` (administrador, cajero/vendedor, supervisor de ventas, encargado de inventario, encargado de facturación, tesorero, contador, jefe de RRHH, empleado, auditor/gerente).

## Product Purpose

A sales system for one business, split into eight modules (Ventas, Inventario, Facturación, Clientes, Contabilidad, Tesorería, RRHH, Reportes) that share one MySQL database. It is a university course project at the Católica, built by eight student groups (one module each), and is also meant to serve a real business afterward.

Success: evaluators can run every module's use cases end to end and the system reads as one coherent product.

## Operating Context

- Blazor WebAssembly frontend (`src/VentasSistema.Web`) consuming an ASP.NET Core API (`src/VentasSistema.Api`), .NET 10, MySQL `sistema_ventas`.
- Each module lives on its own branch and is built by a different group; modules call each other through the API following the call levels in the README.

## Capabilities and Constraints

- Interface language: Spanish, for all labels and messages.
- Roles: only `ADMINISTRADOR` exists in the database today; the other roles are proposed (CU-RRH-10).
- Undecided: whether the same visual system is enforced across all eight modules; target devices (desktop vs phone); accessibility standard.

## Evidence on Hand

- Use cases and actors: `docs/casos-de-uso.md`. Classes and table ownership: `docs/diagrama-clases.md`.
- No real business name, logo, customers or sales data yet; do not invent them.

## Product Principles

1. Every screen maps to a documented use case, so an evaluator can trace it.
2. Clarity over decoration: a grader should understand each screen at first sight.
3. Eight modules, one product: shared terms and patterns beat per-group variations.
