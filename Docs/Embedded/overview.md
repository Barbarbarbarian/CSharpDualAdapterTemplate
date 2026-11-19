# TestDualAdapter — embedded documentation overview

This binary carries its documentation inside itself: every `*.md` file under
`Docs/Embedded/` in the source repository is compiled in as an embedded resource
and can be printed with no network access and no external files.

## Topics

- `overview` (this file) — catalog intro and topic index
- `conventions` — the output-governance contract shared by the CLI and MCP tools
  (error prefix, exit codes, stderr progress, output truncation)

## How to call

- CLI: `TestDualAdapter docs [topic]` — no argument prints this overview
- MCP: invoke the `get_docs` tool with an optional `topic` argument

## Adding a topic

Drop a new lowercase `*.md` file into `Docs/Embedded/` and rebuild — the build
embeds it automatically; there is no manifest to edit. Then add one line to the
topic list above, since this overview is the index users see first.
