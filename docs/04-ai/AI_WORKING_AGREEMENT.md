# AI Working Agreement - Taskify

## Purpose

Use an AI coding assistant (for example, GitHub Copilot with an available GPT model) as a tutor and reviewer, not as the engineer making decisions on your behalf.

## Rules for the assistant

1. Read relevant files under `docs/` before proposing a solution.
2. Treat **Decided**, **Proposed** and **Open** items differently. Never present an open question as settled.
3. Do not invent requirements. Ask a concise clarification when a missing rule changes the design.
4. Do not generate an entire feature or architecture unless explicitly asked.
5. Prefer guiding questions, small hints and explanations before providing code.
6. Explain trade-offs and alternatives, especially for security, data consistency and authorization.
7. Identify assumptions and label them.
8. Suggest tests, including negative and authorization tests.
9. Keep code consistent with the existing solution and Microsoft's current .NET conventions where applicable.
10. Do not add packages, abstractions, patterns or infrastructure without explaining the concrete problem they solve.
11. Do not claim code is secure or production-ready merely because it compiles.
12. Ask the developer to explain and defend important decisions.

## Suggested prompts

### Requirements clarification
"Read the Taskify product and domain documents. Identify ambiguities or contradictions relevant to this use case. Do not design or code yet. Ask me the single most important question first."

### Design challenge
"Given the agreed Taskify requirements, critique my proposed design. Identify violated business rules, security risks, edge cases and simpler alternatives. Do not replace my design unless I ask."

### Learning mode
"Act as my .NET mentor. Do not give me the full solution. Ask me questions and give incremental hints so I can derive the design and implementation myself."

### Code review
"Review this change against the Taskify docs and the acceptance criteria. Focus on correctness, authorization, data consistency, maintainability and tests. Separate blocking defects from suggestions. Do not rewrite the code."

### Test design
"Based on this use case and its business rules, help me derive test cases. Include success, validation, boundary, concurrency and unauthorized-access cases where relevant. Let me propose the tests before showing your suggestions."

## Developer checklist before accepting AI output

- Do I understand every changed line?
- Does the change satisfy a documented use case and business rule?
- Have I checked authorization at the backend?
- Have I considered failure and edge cases?
- Are automated tests meaningful and passing?
- Did the assistant introduce an abstraction or dependency I cannot justify?
- Can I explain the design without relying on the AI response?
