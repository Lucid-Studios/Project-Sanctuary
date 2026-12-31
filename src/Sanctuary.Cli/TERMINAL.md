# Sanctuary terminal preview

Use the .NET 8 SDK in a private writable directory. The first build can fetch dependencies. The demo needs no account, service or GPU. Run each line separately and stop on an error. The main branch changes over time. For a repeatable review, record the commit you tested.

## Download the source

With Git, use these commands in Command Prompt, PowerShell, macOS or Linux.

    git clone --depth 1 https://github.com/Lucid-Studios/Project-Sanctuary.git
    cd Project-Sanctuary

Without Git, [download the main ZIP](https://github.com/Lucid-Studios/Project-Sanctuary/archive/refs/heads/main.zip) in a browser and extract it. Or use these commands in Windows Command Prompt or PowerShell with curl.exe and tar.exe. Start in a new directory to avoid overwriting existing files.

    curl.exe -fL https://github.com/Lucid-Studios/Project-Sanctuary/archive/refs/heads/main.zip -o Sanctuary-main.zip
    tar.exe -xf Sanctuary-main.zip
    cd Project-Sanctuary-main

## Try one check

From the directory containing ProjectSanctuary.sln, run

    dotnet run --project src/Sanctuary.Cli -c Release -- demo

Expect CompletedCold, closed gates and no authority granted. The program saves the status receipt and history under .local/demo in the current directory. Keep that directory private. A successful check describes that invocation only.

## Install a release package

Use a new working directory and the .NET 8 SDK. Download the .nupkg and
SHA256SUMS from the same [GitHub release](https://github.com/Lucid-Studios/Project-Sanctuary/releases).
Place both files in a subdirectory named feed. In PowerShell, compare
the hash with the matching entry before installing.

    Get-FileHash .\feed\LucidStudios.Sanctuary.Preview.0.2.0-alpha.1.nupkg -Algorithm SHA256
    Get-Content .\feed\SHA256SUMS

Stop on a mismatch. The checksum verifies the downloaded bytes against the
published digest. It does not independently establish publisher identity.
Install into a fresh tools directory, then run the included example.

    '<configuration><packageSources><clear /><add key="alpha" value="./feed" /></packageSources></configuration>' | Set-Content -Encoding ascii alpha.config
    dotnet tool install LucidStudios.Sanctuary.Preview --tool-path ./tools --configfile ./alpha.config --version 0.2.0-alpha.1
    ./tools/sanctuary --version
    ./tools/sanctuary assess --example

Expect 0.2.0-alpha.1 and four aligned responses. To remove this installation, run

    dotnet tool uninstall LucidStudios.Sanctuary.Preview --tool-path ./tools

## Install the command from this checkout

Skip this section for a one-time test. The following commands build a local tool package and install it for the current user. They do not require a public package feed for the finished tool. The configuration limits tool installation to this checkout's local feed.

Check for an existing sanctuary command first with `where.exe sanctuary` on Windows or `command -v sanctuary` on macOS and Linux. If one exists, use the isolated option below to avoid a name conflict.

    dotnet pack src/Sanctuary.Cli -c Release -o .local/feed
    dotnet tool install --global LucidStudios.Sanctuary.Preview --version 0.2.0-alpha.1 --configfile src/Sanctuary.Cli/preview.config
    sanctuary --version
    sanctuary demo

If the command cannot be found, reopen the terminal and follow the .NET tool installer's PATH guidance. Remove the user installation with

    dotnet tool uninstall --global LucidStudios.Sanctuary.Preview

For an isolated install, run the pack command above and replace the global install step with

    dotnet tool install --tool-path .local/tools LucidStudios.Sanctuary.Preview --version 0.2.0-alpha.1 --configfile src/Sanctuary.Cli/preview.config

Use `.\.local\tools\sanctuary.exe` on Windows or `./.local/tools/sanctuary` on macOS and Linux in place of sanctuary. To uninstall, run

    dotnet tool uninstall --tool-path .local/tools LucidStudios.Sanctuary.Preview

Uninstalling the command leaves the local receipts and package in place.

## Optional local model exercise

Try the input check yourself first. Only a single YES or NO is accepted.

    sanctuary demo --prompt
    echo NO | sanctuary demo --check

If you already use a local model runner, you can ask it the same public question. For example, choose a local tag from the [Ollama library](https://ollama.com/library), check its license and disk requirements, and replace MODEL_TAG below. The pull downloads weights. Use a local runner and local model, with no remote endpoint or cloud model configured.

    ollama pull MODEL_TAG
    sanctuary demo --prompt | ollama run MODEL_TAG | sanctuary demo --check

Only the fixed question goes to the runner. Never pipe a receipt or personal data. Sanctuary reads the answer as text and does not run it or store it in the receipt. The runner controls its own network use and logs. The receipt's provider flag covers Sanctuary alone. Login is unavailable in this preview.

A match exits with 0. A failed status check returns 1. Invalid arguments or an answer outside the format return 2. A disagreement returns 3. Extra commentary or more than 64 characters is rejected. An answer cannot open a gate.

[Project source and support](https://github.com/Lucid-Studios/Project-Sanctuary)

## Industrial Public Alpha 1

Run `sanctuary assess --example` to check four invented gauges. Expect four
aligned subjects, one repeat and one superseded reading. The following
PowerShell example checks a response that mistakes unavailable evidence for zero.

    @('(engram north 1 0 0)', '(engram south 1 unavailable 0)') | sanctuary assess

Expect one aligned response out of two and a request to reconsider south.
The command reads standard input to the end, prints its judgments and exits.
It makes no calls to a model or service and writes no files. Use anonymous
subject names because output includes those names.

Supply one expression per line, with single spaces and no extra punctuation.

    (engram subject revision evidence response)

- Subject starts with a lowercase ASCII letter, followed by up to 31 lowercase letters, digits or hyphens. Give independent observations distinct names.
- Revision is a positive integer. Evidence is an integer reading, `unavailable` or `withdrawn`. Response is an integer, `hold` or `missing`. Use up to nine decimal digits without leading zeros, plus signs or negative zero.
- A measured value requires the same value. Unavailable or withdrawn evidence requires a hold. Missing means no response was observed. It stays outside the score.
- Each subject contributes at most once. Identical repeats collapse. The highest revision wins regardless of order. Different entries at that revision leave a conflict and no score for that subject. A new revision must carry its own evidence.
- Up to 4,096 lines of 128 characters each are accepted. Each batch stands alone. Include the relevant history when repeating a check. The caller is responsible for source identity and revision order.

Exit 0 means all current responses aligned. Exit 3 indicates disagreement.
Exit 4 indicates missing responses or conflicts and takes precedence over 3.
Exit 2 rejects invalid input. Exit 1 indicates an I/O failure. Discard output
on failure. This check measures agreement with supplied evidence. It cannot
authenticate an instrument, prove an agent understood the task or issue permissions.

For an existing isolated installation, pack as above and use

    dotnet tool update --tool-path .local/tools LucidStudios.Sanctuary.Preview --version 0.2.0-alpha.1 --configfile src/Sanctuary.Cli/preview.config

Keep the previous package in the local feed. To switch back, uninstall only
this isolated tool using the command above and reinstall the previous version
with its exact version number. Check the version and run the demo after each change.
