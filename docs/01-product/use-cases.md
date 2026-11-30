# Use Cases

This is a first-pass catalogue. Detailed acceptance criteria should be added immediately before implementing each vertical slice.

## Identity

### UC-001 - Register an account
A visitor creates a Taskify account.

### UC-002 - Sign in and sign out
A registered user authenticates and can end their session.

### UC-003 - Verify email and recover password
A user verifies their email address or regains access after forgetting their password.

## Personal task management

### UC-004 - Create a task
A signed-in user creates a task and becomes its Owner.

### UC-005 - View and list tasks
A user views tasks they own or are authorized to access.

### UC-006 - Update a task
An authorized user edits task information according to their permission.

### UC-007 - Delete and restore a task
The Owner soft-deletes a task and can later restore it. Restoration does not reinstate former collaborators.

### UC-008 - Organize tasks
A user assigns a status, priority and (if confirmed) category, and can search, filter and sort tasks.

### UC-009 - Mark a task as vital
A user marks or unmarks a task as vital. **Open:** confirm whether this is personal to each user or shared on the task.

## Collaboration

### UC-010 - Share a task
An authorized user shares a task with an existing registered user. Access is granted immediately.

### UC-011 - Change a collaborator's permission
An Owner or Editor changes a collaborator's permission within the permitted transitions.

### UC-012 - Remove a collaborator
An authorized user removes a collaborator. Access is revoked immediately and the affected user is notified.

### UC-013 - Respond to access revocation or task deletion
A collaborator who is currently viewing a task is moved away from the inaccessible task. The backend denies subsequent unauthorized requests.

## Configuration

### UC-014 - Manage custom statuses
The Owner creates, renames or deletes custom statuses, subject to usage constraints.

### UC-015 - Manage custom priorities
The Owner creates, renames or deletes custom priorities, subject to usage constraints.

## Notifications

### UC-016 - View notifications
A user views relevant notifications, including task sharing/access changes and task deletion. **Open:** notification types, read state, retention and delivery behaviour need confirmation.

## Use-case template

For each use case, add:

- **Primary actor**
- **Preconditions**
- **Trigger**
- **Main success flow**
- **Alternate and exception flows**
- **Business rules**
- **Acceptance criteria**
- **Out of scope**

Do not write implementation classes or database tables in a use case.
