# MCP CLI Dual Interface

一个 .NET 项目模板，提供 MCP Server 和 CLI 双接口，支持 AOT 原生编译。

## 项目结构

```
├── Core/          共享核心逻辑（类库）
├── MCP/           MCP Server 入口（stdio 传输）
├── CLI/           命令行入口（System.CommandLine）
└── Tests/         xUnit 测试项目
```

- **Core** — 业务逻辑层，被 MCP 和 CLI 共同引用
- **MCP** — 通过 Model Context Protocol 向 AI 助手暴露工具，使用 stdio 传输
- **CLI** — 面向用户的命令行界面
- **Tests** — 基于 xUnit 的单元测试

## 安装模板

```powershell
# 从本地目录安装
dotnet new install <本仓库路径>

# 从 NuGet 安装（发布后可用）
dotnet new install CyberMaestro.Templates.McpCli
```

## 使用模板创建项目

```powershell
dotnet new mcp-cli -n MyProject
```

创建后，所有 `TestDualAdapter` 命名空间和文件名会自动替换为 `MyProject`。

## 构建

```powershell
dotnet build
```

## 运行测试

```powershell
dotnet test
```

## 发布 AOT 产物

```powershell
# 自动从 Directory.Build.props 读取版本号
.\Publish.ps1

# 手动指定版本号
.\Publish.ps1 -Version 1.0.0
```

脚本会自动检测当前平台（Windows / macOS / Linux），构建 MCP 和 CLI 两个 AOT 原生可执行文件，输出到 `Publish/` 目录。

## MCP Server 配置

在 IDE 的 MCP 客户端（如 Copilot Chat）中添加配置：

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

## 版本管理

版本号集中在 `Directory.Build.props` 中管理，所有项目共享。修改一处即可同步到构建和发布流程。

## 技术栈

- .NET 10.0
- [ModelContextProtocol](https://www.nuget.org/packages/ModelContextProtocol) 1.1.0
- [System.CommandLine](https://www.nuget.org/packages/System.CommandLine) 3.0.0-preview
- xUnit 2.9.3
- AOT (PublishAot)
