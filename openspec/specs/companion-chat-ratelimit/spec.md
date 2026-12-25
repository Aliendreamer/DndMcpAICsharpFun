# companion-chat-ratelimit Specification

## Purpose
The limit on how many chat messages may be sent in a minute.
## Requirements
### Requirement: Chat messages are rate-limited per user
The companion SHALL limit how many chat messages one signed-in user sends in a minute, so people who share a network
address do not share a limit. The limit SHALL be configurable via `RateLimit:MessagesPerMinute` (default 10). When the
limit is exceeded, a user-visible message SHALL appear in the chat instead of sending the message.

#### Scenario: Message sent within limit

- **WHEN** a user sends a message and has not exceeded their limit
- **THEN** the message is processed normally

#### Scenario: Rate limit exceeded

- **WHEN** a user sends more messages than `RateLimit:MessagesPerMinute` within a minute
- **THEN** no request is sent to the model and "You're sending messages too quickly. Please wait a moment." appears in the chat

#### Scenario: Two users behind one address

- **WHEN** one user has reached the limit and another user on the same network address sends a message
- **THEN** the other user's message is processed normally

#### Scenario: Limit resets after a minute

- **WHEN** a user who hit the rate limit waits 60 seconds without sending
- **THEN** they can send messages again normally

### Requirement: Rate limit is enforced in DndChatService
The rate limiter SHALL be applied inside `DndChatService.SendAsync` with the signed-in user's id. The check SHALL occur
before calling the model.

#### Scenario: The limit is checked before the model call

- **WHEN** `SendAsync` is called and the user is over the limit
- **THEN** the model is NOT called and the message is returned immediately
