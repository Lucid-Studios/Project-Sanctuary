# Project Sanctuary

[![Public Core Build](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/public-core-build.yml/badge.svg?branch=main)](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/public-core-build.yml)
[![Core Qualification](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/core-qualification.yml/badge.svg?branch=main)](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/core-qualification.yml)
[![Plugin Validation](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/plugin-validation.yml/badge.svg?branch=main)](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/plugin-validation.yml)

[![Disclosure Boundary](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/public-surface-check.yml/badge.svg?branch=main)](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/public-surface-check.yml)
[![Documentation Integrity](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/org-docs-link-check.yml/badge.svg?branch=main)](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/org-docs-link-check.yml)
[![Repository Standards](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/org-repository-standards.yml/badge.svg?branch=main)](https://github.com/Lucid-Studios/Project-Sanctuary/actions/workflows/org-repository-standards.yml)

## Industrial Public Alpha 1

Project Sanctuary is a .NET 8 developer preview. Use the CLI to inspect
a local command receipt or compare a batch of supplied readings and responses.
The public source includes C# code, PowerShell tools, tests and a separate
local Codex plugin. The CLI package contains the command and its core library.
It does not install the plugin, run a resident AI or reproduce a complete
Sanctuary environment.

For **0.2.0-alpha.1**, check [GitHub Releases](https://github.com/Lucid-Studios/Project-Sanctuary/releases)
for the tool package and checksum. See the [installation guide](src/Sanctuary.Cli/TERMINAL.md#install-a-release-package)
for a local install and removal. The package ID still ends in Preview.
The public software is available under the [MIT License](LICENSE).

**Get the source** from [the main branch](https://github.com/Lucid-Studios/Project-Sanctuary/tree/main)
using **Code → Download ZIP** or a Git clone. Extract the ZIP before following
the guides.

## Which version do I have?

Run `sanctuary --version` for an installed CLI. With source, check the
[package version](src/Sanctuary.Cli/Sanctuary.Cli.csproj) in the revision
you built. A download may predate the documentation you are reading.

| Version | First check | Expected result |
| --- | --- | --- |
| 0.1.0-preview.1 | `sanctuary demo` | Status completes with closed permissions. |
| 0.2.0-alpha.1 | `sanctuary assess --example` | Four current responses align. One repeat and one older revision are excluded. |

## Try an assessment

Run `dotnet run --project src/Sanctuary.Cli -c Release -- assess --example`
from this checkout. The [assessment command](src/Sanctuary.Cli/TERMINAL.md#industrial-public-alpha-1)
reviews local readings and responses, including missing replies, withdrawals
and conflicting revisions. The assessment checks the inputs you provide. It cannot establish their origin or verify a real-world event.

## Start here

**Try the terminal preview** in Command Prompt, PowerShell or a Unix shell
with Git and the .NET 8 SDK. Start in a private writable directory. Run
each line only if the preceding command succeeded.

```sh
git clone --depth 1 https://github.com/Lucid-Studios/Project-Sanctuary.git
cd Project-Sanctuary
dotnet run --project src/Sanctuary.Cli -c Release -- demo
```

The build can download dependencies. The demo writes private receipts under
`.local/demo`. No login or model is required. See the
[terminal guide](src/Sanctuary.Cli/TERMINAL.md) for a ZIP download, an
installable `sanctuary` command and an optional local model exercise.

Try one question first. **Can a command succeed while every permission stays
closed?** Yes. Ask for local status and Sanctuary writes a record called a
*receipt*. You can inspect it without connecting a model or starting a server.

- [Walk through your first receipt](src/Sanctuary.Cli/README.md) with the .NET 8 SDK.
- [Read an example without running anything](src/Sanctuary.Core/README.md).
- [Explore the documentation by question](docs/README.md).

If you opened this checkout in an AI assistant, try asking it:

> Read the local guides without running commands. Explain what status writes,
> why closed gates are a success here and what evidence would still be missing.

Keep local receipts private. They can include paths and operator details.
[Report sensitive concerns privately](SECURITY.md).

## Can I verify Sanctuary myself?

[What does a passing check establish?](docs/ASSESSMENT.md)

Yes. Project Sanctuary is standalone software. You can download the public
source, run the terminal demo and build your own verifier without Obsidian
or email verification.

Start with the terminal demo. Check that the status receipt reports
`CompletedCold`, all gates closed and no authority granted. Then try a
synthetic example with one gate open. Your verifier should flag it.
If you share the result, include the Sanctuary revision and the check
you ran. Keep the original receipt private.

Official Lucid Studios Lab verification and certification both require
[private email review](SUPPORT.md#lab-verification-and-certification).

## What does Prime witness?

Prime is the role responsible for receipts and continuity review. A witness
declaration records what the caller reported. Establishing who independently
witnessed an event requires separate evidence.
[Read the receipt guide](docs/GOVERNANCE_MODEL.md#reading-a-prime-receipt).

## Futures

Why call a Crystallized Mind Entity (CME) industrial? Follow one disputed
water-level reading through engineering, education and civic services in
[Pre-Personification and the Industrialization of Intelligence](docs/FUTURES.md).

## Explore the project

| I want to… | Start with |
| --- | --- |
| Run the checks | [Core tests](tests/Sanctuary.Core.Tests/README.md) |
| Use Codex | [Local plugin](plugins/sanctuary-cme/README.md) and [installation guide](docs/LOCAL_CODEX_PLUGIN_INSTALL.md) |
| Understand the design | [Project background](docs/PROJECT.md) and [research publications](docs/research/README.md) |
| Check what ships | [Preview inventory](docs/PREVIEW.md) and [release boundary](docs/PUBLIC_RELEASE_POSTURE.md) |
| Ask a question or contribute | [Support](SUPPORT.md) and [contribution guide](CONTRIBUTING.md) |

Maintained by Lucid Studios, Department of Agentic Research and Development.
