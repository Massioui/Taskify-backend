# Open Product and Domain Questions

Resolve these before finalizing the affected domain model or implementing the affected feature. Do not silently convert recommendations into requirements.

## Blocking domain questions

### OQ-001 - Scope of custom statuses and priorities
Custom statuses/priorities are shared with collaborators, and deletion is blocked while any task uses the value. Are definitions:
- shared across all tasks owned by one user, and visible to collaborators of each task;
- defined separately for each task; or
- shared at another scope?

This is important because a value used by multiple tasks cannot naturally be owned by only one task.

### OQ-002 - Notifications
When a task is deleted or access is revoked, should the affected user receive:
- a persistent notification in the notification center;
- an immediate real-time event when online; or
- both?

**Recommendation:** persist the notification and use SignalR as an optional real-time delivery mechanism. Backend authorization remains authoritative.

### OQ-003 - Renaming a custom status or priority
If a custom status is renamed, should all tasks using that status display the new name?

**Recommendation:** yes; tasks should reference a shared definition rather than store a copied name. Confirm after OQ-001 establishes the definition's scope.

### OQ-004 - Account deletion
If a user deletes their entire Taskify account while they own tasks or collaborate on other people's tasks, what should happen?
Consider owned tasks, active memberships, notifications, audit history and personal data deletion.

### OQ-005 - Membership management boundaries
Can an Editor remove another Editor or Viewer? Can a collaborator revoke access for someone they personally shared the task with? The current permission rules describe granting/updating permissions but do not fully define removal authority.

### OQ-006 - Vital task semantics
Is the vital/favourite marker personal to each user, or shared by all collaborators on the task?

### OQ-007 - Completion semantics
When a custom status marked as completed is assigned, should the task be considered completed? Should `CompletedAt` be set? What happens if that status is later changed so it no longer represents completion?

### OQ-008 - Ownership transfer
Is ownership transfer part of V1? If yes, define who can initiate it, whether the recipient must accept, and what happens to the former Owner's access.

## Decisions log

When a question is answered, record the decision here with its date and rationale, then update the affected requirements and business rules. Remove it from the open list only after all related documents are consistent.
