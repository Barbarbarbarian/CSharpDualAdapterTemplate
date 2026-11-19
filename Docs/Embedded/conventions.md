# Output governance conventions

Contracts every command and tool in this codebase follows, so that machine
consumers (shell scripts, AI agents) get clean, predictable output while humans
still get useful feedback.

## Result lines and exit codes (CLI)

- Results go to stdout, written via `CliHelper.WriteResult`, which returns the
  process exit code: 1 when the result starts with the `Error:` prefix, else 0.
- An error is any result produced by `ErrorResult.Error` /
  `ErrorResult.FromException` — both emit the `Error:` prefix.
- The prefix is a cross-interface contract: do not localize or reformat it.

## Progress vs results

Progress messages go to stderr, and only when stderr is a real terminal:
`ProgressWriter.Instance?.WriteLine("...")`. When output is redirected (piped or
captured by an agent), progress is silent and stdout carries only results.

## Exception mapping

Never let raw exceptions reach the top level. Map them with
`ErrorResult.FromException` — it covers the common IO/format/argument cases with
actionable messages and falls back to type name + message for everything else.

## MCP output truncation

Anything an MCP tool returns goes through `McpOutput.Truncate`, which caps the
output at `TemplateConfig.McpOutputMaxLength` (default 500 KB), cuts at a newline
boundary, and appends a note telling the caller how to get full results. The cap
is tunable at runtime via the `MCP_OUTPUT_MAX_LENGTH` environment variable — no
rebuild needed.

## Parameter parsing

CLI options and MCP parameters parse through `ParseHelper`: `0x`-prefixed hex
integers, decimal integers, hex strings, and `??`-wildcard patterns. Bad input
raises `FormatException`, which `ErrorResult.FromException` renders as
`Error: Invalid input format...`.
