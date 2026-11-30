# Business Rules

**Status:** Baseline captured from product discussions. Rules depending on unresolved questions are marked accordingly.

## Ownership

- **BR-001:** The user who creates a task automatically becomes its Owner.
- **BR-002:** A task has exactly one canonical Owner.
- **BR-003:** Ownership cannot be granted through ordinary task sharing; ownership transfer is a separate operation and is not yet specified.
- **BR-004:** Only the Owner can delete or restore a task.

## Sharing and permissions

- **BR-005:** Only registered Taskify users can be added as collaborators.
- **BR-006:** Sharing grants access immediately; there is no invitation-acceptance step in V1.
- **BR-007:** The Owner can share with Editor or Viewer permission.
- **BR-008:** An Editor can share with Editor or Viewer permission.
- **BR-009:** A Viewer cannot grant or change permissions.
- **BR-010:** A collaborator cannot change the Owner's permission or become Owner through ordinary sharing.
- **BR-011:** An Owner can promote or demote collaborators between Editor and Viewer.
- **BR-012:** An Editor can promote a Viewer to Editor and demote an Editor to Viewer.
- **BR-013:** A Viewer cannot manage collaborator permissions.
- **BR-014:** A user has at most one active membership for a given task. A database uniqueness constraint is a proposed implementation safeguard.
- **BR-015:** Re-sharing an existing collaborator should update their permission rather than create a duplicate membership. Confirm exact UI/API behaviour against the permission matrix before implementation.

## Custom configuration

- **BR-016:** System statuses are Not Started, In-Progress and Completed.
- **BR-017:** System priorities are Extreme, Moderate and Low.
- **BR-018:** System-defined statuses and priorities cannot be edited or deleted.
- **BR-019:** Only the Owner manages custom statuses.
- **BR-020:** Only the Owner manages custom priorities.
- **BR-021:** Custom statuses and priorities are shared with task collaborators.
- **BR-022:** A status cannot be deleted while it is assigned to one or more tasks.
- **BR-023:** A priority cannot be deleted while it is assigned to one or more tasks.
- **BR-024:** A custom status can be designated as representing completion.
- **BR-025:** The exact scope of custom status/priority definitions (per task, per owner, or another scope) is unresolved and must be decided before modelling.

## Task deletion and restoration

- **BR-026:** Task deletion is a soft delete.
- **BR-027:** When a shared task is deleted, collaborators are notified.
- **BR-028:** A deleted task is inaccessible to collaborators.
- **BR-029:** Only the Owner can restore a deleted task.
- **BR-030:** Restoring a task does not restore its previous collaborators.
- **BR-031:** The Owner must explicitly share a restored task again.

## Access revocation

- **BR-032:** Removing a collaborator immediately revokes their access to the task.
- **BR-033:** A revoked collaborator cannot access task-specific information through subsequent backend requests.
- **BR-034:** The affected collaborator is notified of access revocation.
- **BR-035:** If the collaborator is viewing the task, the client should navigate away and clear task-specific state.
- **BR-036:** Backend authorization must reject unauthorized requests regardless of frontend state or visibility.
- **BR-037:** Revocation remains effective even if the collaborator is offline or disconnected.

## Rules needing further definition

- Whether an Editor can remove another Editor or Viewer.
- Whether a collaborator can revoke access for a member they previously added.
- Whether task ownership can be transferred, and under what constraints.
- What happens to memberships and audit history when an account is deleted.
- Whether notifications are persistent, real-time, or both.
- Whether "vital" is personal to the user or shared by all collaborators.
