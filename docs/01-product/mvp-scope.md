# MVP Scope

**Status:** Working baseline; items marked proposed/open need confirmation.

## In scope - V1 baseline

### Account and profile
- User registration and login.
- Logout.
- Email verification and password recovery.
- Basic profile management.
- Local authentication first.
- Google sign-in is a possible follow-up, not a prerequisite for the first slice.

### Task management
- Create, view, edit and delete tasks.
- List and organize tasks.
- Assign a due date.
- Assign a status and priority.
- Search, filter and sort (exact filter set to be specified with the relevant use case).
- Mark tasks as vital/favourite, if retained from the Figma flow.

### Task collaboration
- Share a task with an existing registered user.
- Grant Editor or Viewer access.
- Change permissions subject to the permission rules.
- Remove a collaborator and revoke access immediately.
- No invitation acceptance workflow in V1: access is granted immediately.

### Task configuration
- Predefined system statuses: Not Started, In-Progress, Completed.
- Predefined system priorities: Extreme, Moderate, Low.
- System-defined values cannot be edited or deleted.
- Custom statuses and priorities are supported.
- Custom configuration is shared with the task's collaborators.
- Only the task Owner manages custom statuses and priorities.
- A status or priority cannot be deleted while it is in use.

### Notifications and task lifecycle
- Collaborators are notified when task access is revoked.
- Collaborators are notified when a shared task is deleted.
- Task deletion is soft deletion.
- Only the Owner can restore a deleted task.
- A restored task has no active collaborators; the Owner must share it again.

## Candidate follow-ups - not committed to V1

- Calendar experience.
- Real-time updates using SignalR.
- External identity providers such as Google.
- More advanced audit history and operational monitoring.

## Explicitly out of scope for V1

- Workspaces.
- Microservices.
- Chat and comments.
- File attachments.
- Recurring tasks.
- Mobile applications.
- Advanced analytics.

## Scope discipline

Do not add a technology or feature merely because it may be useful later. Add it when a confirmed requirement justifies it.
