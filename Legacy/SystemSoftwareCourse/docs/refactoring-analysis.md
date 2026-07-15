# Initial refactoring analysis

## Findings

1. Parsing logic is embedded in WinForms and Windows Store page classes, which
   prevents deterministic tests and reuse.
2. Several stages read absolute paths under former user profiles. Input should
   instead be supplied as text or a stream by the UI boundary.
3. Fixed-size arrays, mutable static state, and sentinel strings make malformed
   input difficult to diagnose and can silently truncate results.
4. Lexer, grammar, parse-tree rendering, type collection, and memory accounting
   are combined in single classes of 500-1,500 lines.
5. The Windows Store projects require obsolete SDKs and historical signing
   configuration. They are preserved as source, not treated as current builds.
6. `SS 5` duplicates the core files from `SS 5 (total memory withdraw)` exactly;
   the duplicate path is retained only as historical evidence.

## First completed step

The modernized project introduces a pure `PascalLexer` with explicit token
kinds, source offsets, deterministic error reporting, and xUnit coverage. It
accepts source text directly and handles the comment markers and punctuation
used by the original samples.

## Next safe steps

- represent grammar rules as immutable data rather than static string arrays;
- build a parser that consumes tokens without any UI types;
- model declarations and array bounds with typed records;
- move memory-size calculations into a tested semantic-analysis service;
- add adapters only after the core behavior is characterized by tests.

The historical files under `original` must remain byte-exact. Further changes
belong under `modernized` or on a normal development branch.
