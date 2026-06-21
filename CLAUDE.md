# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Architecture

This project follows **Clean Architecture** principles with a layered structure where dependencies point inward:

- **Entities / Domain** — core business models and rules, no dependencies on outer layers
- **Business / Application Layer** — use cases and business logic, depends only on domain entities
- **Data / Infrastructure Layer** — data access, ORM, external services; implements interfaces defined in the business layer
- **Presentation / UI Layer** — controllers, views, API endpoints; depends on the business layer

## SOLID Principles

- **Single Responsibility** — each class has one reason to change; keep controllers thin and push logic into services
- **Open/Closed** — extend behavior via new implementations or derived classes rather than modifying existing ones
- **Liskov Substitution** — subtypes must be substitutable for their base types without altering correctness
- **Interface Segregation** — prefer narrow, focused interfaces over large general-purpose ones
- **Dependency Inversion** — depend on abstractions (interfaces), not concrete implementations; wire dependencies via constructor injection
