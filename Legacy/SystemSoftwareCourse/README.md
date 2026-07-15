# System Software Course (2012-2015 archive)

This collection reconstructs ten related C# laboratory stages that were split
between three loose folders and the manual archive `SS проекты.zip`.

## Preservation

- Source-only tag: `original-system-software-course-2012-2015`
- Source-only tag target: `84bc6d14b37ad4fce62bd142799f39d7702b37d0`
- Public historical files: 160 byte-verified files
- Original ZIP entries: 499, including 410 files and 89 directory records
- Exact local-only bundle: `ss-projects-original-zip.bundle`

The exact ZIP is intentionally local-only. It contains four historical
`TemporaryKey.pfx` signing keys, compiled applications, Visual Studio databases,
and user-state files. Those objects are not part of this public branch.

`preservation/source-file-metadata.csv` records each published file's original
container, old path, timestamps, size, and SHA-256 hash. The original loose
folders remain independently represented in the private
`legacy-programming-projects-archive` repository.

## Recovered scope

The useful sequence covers a basic lexer, later lexical-analysis revisions, a
hash-table exercise, syntax-parser revisions, and a Windows Store memory/type
analysis application. `SS6` is retained because it was part of the archive, but
its application page is still the generated empty template.

The two folders `SS 5` and `SS 5 (total memory withdraw)` contain byte-identical
core application files. Both names remain in the historical snapshot, while Git
stores their identical blobs only once.

See `docs/stage-catalog.md` for the old names and recovered purpose. See
`docs/refactoring-analysis.md` for limitations and the modernization boundary.

## Modernized sample

`modernized/SystemSoftwareLabs.Core` extracts the first reusable concern from
the UI-bound projects: a deterministic lexer for the Pascal-like examples used
by the original labs. It has no WinForms or Windows Store dependency.

Run the tests with the current .NET SDK:

```powershell
dotnet test .\Legacy\SystemSoftwareCourse\modernized\SystemSoftwareLabs.slnx
```

The modernized lexer is an initial refactoring, not a claim of feature parity
with the historical parser and memory-analysis UI.
