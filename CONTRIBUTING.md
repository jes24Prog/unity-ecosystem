# Contributing to Unity Development Ecosystem

Thank you for your interest in contributing to our professional Unity Development Starter Kit! We aim to build a high-quality, production-ready ecosystem for developers.

## Code of Conduct

By participating in this project, you agree to abide by our [Code of Conduct](CODE_OF_CONDUCT.md).

## Coding Standards

Please adhere to the following when writing C# code for the framework:
- Follow **SOLID** principles.
- Use **Clean Architecture** patterns.
- Follow **industry-standard naming conventions**:
  - PascalCase for ClassNames, MethodNames, Properties.
  - camelCase for local variables and parameters.
  - `_camelCase` with a leading underscore for private and protected member variables.
  - Prefix interfaces with an `I` (e.g., `IService`).
- Ensure all public APIs are documented with XML comments.
- Do not check in compilation errors or unfinished code without proper preprocessor directives.
- Always include Unit/PlayMode tests for core systems.

## Git Workflow

1. Fork the repository and create your branch from `main` or the active release branch.
2. Follow semantic commit naming conventions:
   - `feat: add new dialogue node branching`
   - `fix: resolve race condition in save encryption`
   - `docs: update setup steps for URP/HDRP`
   - `refactor: optimize event bus dispatch lookup`
3. Submit a Pull Request targeting `main`. Ensure all CI check passes.
