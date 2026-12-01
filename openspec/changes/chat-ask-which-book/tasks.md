# Tasks

## 1. Detection

- [x] 1.1 `BookMentions`: keys, full names, aliases; finds named books in a text; unit tests
- [x] 1.2 `NamedEntityLookup` exposes name, source book and text for matches; versions grouping with token F1 < 0.9; unit tests

## 2. Chat turn

- [x] 2.1 `RunTurnAsync` asks without a model call when versions differ and no book is named (question or earlier message); `ChatTurnResult.AskedBooks`; unit tests
- [x] 2.2 Follow-up: after the app's question, a named book adds the system note for the model; unit tests

## 3. Eval

- [x] 3.1 `/admin/eval/turn` takes prior messages and returns `askedBooks`; `.http` and Insomnia updated
- [x] 3.2 ModelEval full mode answers the book question from the case's evidence and grades the second reply

## 4. Measure

- [x] 4.1 Reference and cross-check runs (scores only for cross-check); record results
