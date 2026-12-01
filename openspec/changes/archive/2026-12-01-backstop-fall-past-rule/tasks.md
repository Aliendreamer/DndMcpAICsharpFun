## 1. Fall through past rule and lore matches

- [x] 1.1 `NamedEntityBackstopChatClient.TopNamedIds` drops rule/lore ids first, then takes the top tier of the rest
- [x] 1.2 Unit test: a rule top match with a monster below adds the monster; only rule/lore matches add nothing
- [x] 1.3 Measure: reference 55/59 (8 min), cross-check 47/53 + 1 infra error (8 min)
