# Recovered stage catalog

The commit order follows the best recoverable project chronology. Per-file
timestamps remain authoritative and are recorded in the preservation manifest.

| Original name | Historical commit | Recovered purpose | Assessment |
| --- | --- | --- | --- |
| `System Softaware Lab 1` | `84d3e98` | Initial WinForms shell | Incomplete: the load handler contains an invalid `TreeNode` construction. |
| `System software step 2` | `bd61caf` | Early lexical-analysis experiment | Reads a hard-coded desktop file and mixes analysis with WinForms state. |
| `SS2 Main module` | `619b6dc` | Smaller lexer/main-module revision | Keeps a hard-coded local path and fixed-size arrays. |
| `SystemSoftaware` | `fbd68a1` | Hash-table and collision experiment | Substantial code, but tightly coupled to a single form and mutable globals. |
| `SS 2 RC` | `aee9e1f` | Expanded lexer/parser revision | Adds token recognition and grammar checks in a 500-line form class. |
| `SS4` | `ee0374a` | WinForms syntax parser | Introduces rule tables and parse-tree output in a 700-line form class. |
| `SS6` | `c7e33f5` | Windows Store project shell | The main page is still the empty generated template. |
| `SS 4 (Parser)` | `a4164d4` | Windows Store parser and optimizer UI | The 1,500-line page combines tokenization, parsing, view models, and navigation. |
| `SS 5 (total memory withdraw)` | `7da6b39` | Type/variable memory analysis | Extends the lexer with type tables and memory-size calculations. |
| `SS 5` | `84bc6d1` | Later manual copy of the SS5 application | Core files are byte-identical to the preceding stage; backup metadata differs. |

`Scheme One` and `Process Manager` were reviewed separately and are not part of
this sequence: the former is a drawing exercise, while the latter is only a WPF
window shell.
