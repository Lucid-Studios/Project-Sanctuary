# Sanctuary for Codex

Use the plugin when you want Codex to work with the local Sanctuary tool.
For a first look, [try status without installing the plugin](../../src/Sanctuary.Cli/README.md).

## What is in this folder?

- [Plugin metadata](.codex-plugin/plugin.json) identifies the plugin and its assets.
- [Operator and assistant instructions](skills/sanctuary-cme/SKILL.md) describe scope and commands.
- [PowerShell wrapper](scripts/Invoke-SanctuaryCme.ps1) passes requests to the repository tool.

Follow the [local installation guide](../../docs/LOCAL_CODEX_PLUGIN_INSTALL.md)
when ready. In a fresh Codex thread, ask which actions require separate
review before requesting any execution. Installing the plugin grants no
authority to activate a service, publish data or call a provider.

[Plugin release path](../../docs/CODEX_PLUGIN_RELEASE_PATH.md) · [Home](../../README.md)
