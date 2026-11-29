## MODIFIED Requirements

### Requirement: The chat sends only a bounded recent window of history to the model

Because think-on reasoning cost grows with prompt size, `DndChatService` SHALL send at most the most
recent N conversation messages (a fixed constant window, N = 12) to the chat model on each request, in
addition to the system persona message and, when the conversation has notes, the one system message holding
them. When the conversation has notes, only the messages after the exchanges the notes cover are candidates for
the window. The full conversation MAY still be loaded, displayed, and persisted — only the messages passed to
the model are windowed — so latency stays bounded regardless of how long the conversation grows.

#### Scenario: History longer than the window is truncated for the model

- **WHEN** the conversation has no notes, the in-memory conversation history contains more than N messages and a
  request is sent
- **THEN** the messages passed to the chat model SHALL be exactly one system persona message followed by
  the last N history messages (the current user message included), and SHALL NOT contain older messages

#### Scenario: Short history is sent in full

- **WHEN** the conversation has no notes and the in-memory conversation history contains N or fewer messages
- **THEN** the messages passed to the chat model SHALL be the system persona message followed by the
  entire history

#### Scenario: Notes take the place of the turns they cover

- **WHEN** the conversation has notes covering its first exchanges
- **THEN** the messages passed to the chat model SHALL be the system persona message, the notes message, and at
  most the last N messages after the covered exchanges
