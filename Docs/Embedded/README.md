# Embedded docs directory (Docs/Embedded/)

Every `*.md` file here is compiled into TestDualAdapter.Core as an embedded resource
(see the wildcard `EmbeddedResource` in TestDualAdapter.Core.csproj) and served at
runtime by `DocCatalog` — **the external files are the single source**; the content
inside the binaries is a build artifact. Never hand-write documentation strings in
code and "sync" them back here.

Consumers (one catalog, both interfaces):

- CLI: `TestDualAdapter docs [topic]`
- MCP: the `get_docs` tool

Rules:

- One file = one topic; the topic is the file name without the `.md` extension.
- Keep file names lowercase — resource lookups are case-sensitive.
- Keep the directory flat (no subdirectories) in this template.
- `overview.md` is what a no-argument call prints; keep its topic list up to date
  when adding or removing files — it is the hand-written index.
- Only content that gets embedded into binaries belongs here; human-facing
  documents (README, design notes) live elsewhere in the repo.
