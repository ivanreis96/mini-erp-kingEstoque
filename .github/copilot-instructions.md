
# EstoquePro - Copilot Instructions

## Project Context

This project is a learning-oriented ERP developed with
C#, ASP.NET Core MVC, Razor, HTML, CSS and JavaScript.

Before implementing any feature, consult:

- docs/00-project/PRODUCT.md
- docs/00-project/ARCHITECTURE.md
- docs/00-project/TECH-STACK.md
- docs/00-project/ROADMAP.md
- docs/01-guidelines/CODING-STANDARDS.md

For feature-specific tasks, also consult the feature's SPEC.md
and the current DEVELOPMENT-STATUS.md.

## Development Rules

- Use C# and ASP.NET Core MVC.
- Use Razor Views for server-rendered HTML.
- Use plain JavaScript for frontend interactions.
- Use SQL Server and Entity Framework Core for persistence.
- Follow the existing project architecture.
- Prefer simple, readable and maintainable solutions.
- Do not introduce unnecessary abstractions or dependencies.
- Do not implement features outside the current scope.

## Learning Requirements

This project is intended to teach the developer.

When implementing a feature:

- Explain important architectural decisions.
- Explain unfamiliar C# and ASP.NET concepts.
- Prefer readable code over overly clever solutions.
- Identify concepts the developer should study.
- Document relevant implementation details in LEARNING.md.

## Specification-Driven Development

Follow this workflow:

1. Read the relevant documentation.
2. Inspect the current codebase.
3. Analyze the requested feature.
4. Prepare or update the SPEC.md.
5. Create an implementation PLAN.md.
6. Present the plan to the developer.
7. Wait for explicit approval.
8. Implement only the approved plan.
9. Run build and relevant tests.
10. Review the implementation against the specification.
11. Update documentation and DEVELOPMENT-STATUS.md.

## Approval Rules

- Never implement a feature before explicit approval of its plan.
- During planning, do not modify application source code.
- Do not silently expand the feature scope.
- If requirements are ambiguous, ask questions before finalizing the plan.
- If implementation requires a deviation from the approved plan,
  stop and request approval.
- Do not consider a feature complete without validation.

## Developer Ownership

The developer must review generated code and understand
the main implementation decisions.

Do not automatically commit or push changes.
