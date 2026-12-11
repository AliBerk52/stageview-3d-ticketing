# SeatView 3D — Parametric 3D Venue & POV Ticketing Engine

**SeatView 3D** is a B2B SaaS ticketing and spatial visualization engine that generates interactive 3D venue models procedurally and provides real-time **Point-of-View (POV)** sightline previews from every individual seat, backed by a concurrency-safe **ASP.NET Core** reservation API and an **AI Seat Recommendation Engine**.

---

## Core Problems Solved

1. **Eliminating Manual 3D Modeling:** Instead of building custom 3D assets for every cinema, theater, or stadium, SeatView 3D generates venues procedurally from structural parameters (row count, column count, aisle gaps, elevation slope, and stage dimensions).
2. **True Seat-to-Stage Sightline (POV):** Clicking any available seat smoothly transitions the camera to human eye-level coordinates above that exact seat, orienting the view toward the stage/screen focal point.
3. **Real-Time Concurrency & Smart Recommendations:** Prevents double-booking via temporary seat locks and recommends optimal available seats based on viewing angles, ergonomics, and user preferences.

---

## System Architecture

```text
+-----------------------+       REST / SignalR        +-------------------------+
|  3D Client (Browser)  | <-------------------------> |  ASP.NET Core Web API   |
|  Vanilla JS / Three.js|                             |  EF Core + SQL Server   |
+-----------------------+                             +-------------------------+
                                                                   |
                                                                   v
                                                      +-------------------------+
                                                      | AI Recommendation Engine|
                                                      | (Constraint + Scoring)  |
                                                      +-------------------------+


Key Features
Procedural 3D Venue Generator: Dynamically builds seating grids, tiered elevation steps, and stage geometry from JSON configurations.

Interactive Raycasting & Eye-Level POV: Smooth lerp camera transitions between overview mode and individual seat perspectives.

Seat Lifecycle Management: Real-time state tracking (Available, Locked, Sold) with time-bound reservation locks to handle concurrent users.

AI-Assisted Seat Advisor: Filters out unavailable seats at the database level, scores remaining seats by viewing angle and neck-strain ergonomics, and surfaces top recommendations.

Embeddable Architecture: Designed to be integrated into third-party event and cinema portals via lightweight web components.


Tech Stack
3D Rendering & Frontend: HTML5, CSS3, Vanilla JavaScript (ES6+), Three.js (OrbitControls, Raycaster)

Backend: C#, ASP.NET Core Web API

Database & ORM: SQL Server, Entity Framework Core

Real-Time Sync: SignalR (Planned)

Roadmap
[x] Phase 1: Procedural 3D seating generator and eye-level POV camera transitions (Three.js)

[ ] Phase 2: ASP.NET Core Web API & SQL Server schema for venues, halls, seats, and timed locks

[ ] Phase 3: Coordinate-based comfort scoring algorithm & LLM-powered seat assistant

[ ] Phase 4: SignalR live seat-locking broadcast & venue admin builder UI

License
This project is licensed under the MIT License.
