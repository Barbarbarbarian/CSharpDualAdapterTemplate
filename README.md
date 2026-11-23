# MCP CLI Dual Interface

A .NET project template providing both an MCP Server and a CLI interface, with AOT native compilation support.

## Project Structure

```
├── Core/          Shared core logic (class library)
├── MCP/           MCP Server entry point (stdio transport)
├── CLI/           Command-line entry point (System.CommandLine)
└── Tests/         xUnit test project
```

- **Core** — business logic layer, referenced by both MCP and CLI
- **MCP** — exposes tools to AI assistants via the Model Context Protocol, using stdio transport
- **CLI** — user-facing command-line interface
- **Tests** — unit tests based on xUnit

## Installing the Template

```powershell
# Install from a local directory
dotnet new install <path-to-this-repo>

# Install from NuGet (once published)
dotnet new install CyberMaestro.Templates.McpCli
```

## Creating a Project from the Template

```powershell
dotnet new mcp-cli -n MyProject
```

After creation, all `TestDualAdapter` namespaces and file names are automatically replaced with `MyProject`.

## Building

```powershell
dotnet build
```

## Running Tests

```powershell
dotnet test
```

## Publishing AOT Artifacts

```powershell
# Version number is read automatically from Directory.Build.props
.\Publish.ps1

# Specify the version manually
.\Publish.ps1 -Version 1.0.0
```

The script auto-detects the current platform (Windows / macOS / Linux), builds both the MCP and CLI native AOT executables, and writes them to the `Publish/` directory.

## MCP Server Configuration

Add the server to your IDE's MCP client (e.g. Copilot Chat):

```json
{
  "mcpServers": {
    "TestDualAdapter": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "TestDualAdapter.MCP"]
    }
  }
}
```

## Embedded Documentation

The project carries its documentation inside the binaries. Markdown files under
`Docs/Embedded/` are compiled into `TestDualAdapter.Core` as embedded resources
(wildcard wiring in the csproj) and served by `DocCatalog` through both interfaces:

- CLI: `TestDualAdapter docs [topic]` — no argument prints the overview
- MCP: the `get_docs` tool (omit `topic` for the overview)

To add a topic, drop a lowercase `*.md` file into `Docs/Embedded/` and rebuild —
there is no manifest to maintain. Keep the topic list in `overview.md` up to
date; see `Docs/Embedded/README.md` for the rules.

## Versioning

Version numbers are managed centrally in `Directory.Build.props` and shared by all projects. Change it in one place and it propagates to both the build and the publish flow.

## Tech Stack

- .NET 11.0
- [ModelContextProtocol](https://www.nuget.org/packages/ModelContextProtocol) 2.4.0
- [System.CommandLine](https://www.nuget.org/packages/System.CommandLine) 3.0.0
- xUnit 2.9.3
- AOT (PublishAot)

## License

[MIT](LICENSE)
