# Taskify documentation

This folder contains the current product and domain baseline for Taskify.

## Status convention

- **Decided**: explicitly agreed product behaviour.
- **Proposed**: a recommendation that still needs your approval.
- **Open**: a question that must be answered before the affected design or implementation is finalized.

Do not treat proposed or open items as requirements.

## Documents

1. `01-product/vision.md` — product purpose, audience and scope.
2. `01-product/mvp-scope.md` — MVP capabilities and exclusions.
3. `01-product/use-cases.md` — user goals and primary flows.
4. `02-domain/business-rules.md` — explicit business rules.
5. `02-domain/domain-glossary.md` — shared language.
6. `02-domain/open-questions.md` — unresolved product/domain decisions.
7. `03-engineering/architecture-baseline.md` — current technical direction, not a detailed design.
8. `04-ai/AI_WORKING_AGREEMENT.md` — how to use an AI coding assistant without outsourcing engineering judgement.

## How to maintain these docs

- Update a document when a decision changes; do not leave conflicting versions.
- Record consequential technical decisions as ADRs in `03-engineering/decisions/`.
- Keep requirements independent of implementation details where possible.
- Add acceptance criteria to a use case before implementing its vertical slice.
- A feature is not ready for a sprint while a critical business rule is ambiguous.

## Before Sprint 1

Resolve the blocking questions in `02-domain/open-questions.md`, then select one small vertical slice and write its acceptance criteria. Do not design every future feature in detail now.
