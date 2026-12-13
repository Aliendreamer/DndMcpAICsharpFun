## ADDED Requirements

### Requirement: Admin link for admins

The sidebar SHALL show an "Admin" link to `/admin` only to users holding `dnd-admin`, in place of the former "Review"
link. It SHALL stay active on every `/admin/...` route.

#### Scenario: Admin sees the link

- **WHEN** an admin views any page
- **THEN** the sidebar shows "Admin" and no separate "Review" link

#### Scenario: Player does not

- **WHEN** a user without `dnd-admin` views any page
- **THEN** the sidebar shows no Admin link
