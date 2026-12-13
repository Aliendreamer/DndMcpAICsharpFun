## REMOVED Requirements

### Requirement: A book-derived IsRealEntity predicate SHALL gate gated-prior no-match candidates in both official and keyless books
**Reason**: The IsRealEntity gate guarded LLM extraction candidates, which are removed.
**Migration**: None; the programmatic path does not use it.

### Requirement: A refute-biased web authority referee SHALL label sourceless candidates without dropping them
**Reason**: The web authority referee and the WebAuthorityReferee config section are removed.
**Migration**: None; entities from the programmatic path carry authority `book`.
