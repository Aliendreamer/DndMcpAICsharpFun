# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions"></a> Namespace DndMcpAICsharpFun.Features.Campaigns.Sessions

### Classes

 [Attendance](DndMcpAICsharpFun.Features.Campaigns.Sessions.Attendance.md)

The session that takes people now, and the Owner, Co-DMs and Players: DMs first, then by name.

 [AttendanceRepository](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository.md)

Who joined the campaign's session and with which heroes. The members and admins read it; the database functions
check the caller and write it. A change is announced for every campaign it touched, also one the person left.

 [AttendingHero](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingHero.md)

A hero of a person; <code class="paramref">InSession</code> when it was chosen and its owner joined.

 [AttendingPerson](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendingPerson.md)

Someone who plays in the campaign; <code class="paramref">State</code> is null while they have not answered.

 [JournalItem](DndMcpAICsharpFun.Features.Campaigns.Sessions.JournalItem.md)

One row of a session's journal. <code class="paramref">Id</code> is the id of the original (for an encounter, the campaign's
copy) and <code class="paramref">At</code> when it was made (for an encounter, when it was put into the session).

 [SessionCursor](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionCursor.md)

Where the next page starts: after this start and id in the newest-first order.

 [SessionJournal](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionJournal.md)

What happened in a session, in order. Every source is read as the caller, so each keeps its own rule, and nothing
says how much the caller cannot see.

 [SessionPage](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionPage.md)

One page of sessions, newest first; <code class="paramref">HasOlder</code> says another page follows.

 [SessionRepository](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionRepository.md)

The campaign's sessions and what is linked to them. The Owner and Co-DMs of a live campaign write sessions, everyone
who can see the campaign reads them, and a note is linked by its writer only. Row-level security decides; a refusal
returns null/false and announces nothing.

 [SessionView](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionView.md)

A session as the pages show it. <code class="paramref">Number</code> is its place in the order of the start times.

### Enums

 [AttendanceResult](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceResult.md)

 [JournalKind](DndMcpAICsharpFun.Features.Campaigns.Sessions.JournalKind.md)

What a row of the journal is; rows of the same moment are ordered in this order.

