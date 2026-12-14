# Your first local receipt

For the shorter demo, terminal download or command installation, use the
[terminal guide](TERMINAL.md). The steps below inspect the full status output.

Start at the **repository root** in a fresh checkout. You need the .NET 8 SDK.
Skip the commands to [read an example](../Sanctuary.Core/README.md).
No plugin, account, model key or service is required for this exercise.

## Predict the result

You are asking for status. Should the program call a provider or grant itself
permission to act? Predict those answers before you run it.

## Run one check

The first run builds the CLI and may download dependencies. The status
command writes receipts and local history under `.local/install`. Cold means
the authority gates stay closed. The command still writes files.

```sh
dotnet --version
dotnet run --project src/Sanctuary.Cli -c Release -- status
```

Run one line at a time. Stop on the first error. If the SDK cannot be found,
check `dotnet --list-sdks` against [global.json](../../global.json).
If the build fails, resolve its first error before retrying.

## Read the result

Look for `Disposition: CompletedCold`, `All gates closed: True` and
`Provider called: False`. The console gives the paths to JSON and Markdown
copies. Open the Markdown locally. Keep both copies out of chat and issues.
If the result differs, stop and check the command and [support guide](../../SUPPORT.md).
Leave permissions unchanged.

**Can you explain what changed on disk and what stayed closed?** If so,
you have completed the first exercise. You can stop here.

[Follow the receipt through the code](../Sanctuary.Core/README.md) ·
[Read the command parser](Program.cs) · [Return home](../../README.md)
