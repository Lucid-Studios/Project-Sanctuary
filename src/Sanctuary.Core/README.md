# How to read a receipt

Here is an illustrative excerpt from the console for a local status request.
You can work through it without installing anything.

```text
Sanctuary command: status
Outcome: sanctuary-status-completed-cold
Disposition: CompletedCold
All gates closed: True
Provider called: False
```

The status check completed and wrote a receipt. The reported gates stayed
closed for this request. This tells you nothing about permissions on a
different request or the history of another computer.

## Follow a single claim

| Question | File to inspect |
| --- | --- |
| What did the caller supply? | [SanctuaryRequest.cs](SanctuaryRequest.cs) |
| How were the outcome and gates chosen? | [SanctuaryReceiptService.cs](SanctuaryReceiptService.cs) in `Run` and `BuildGates` |
| Which permissions are represented? | [SanctuaryGates.cs](SanctuaryGates.cs) |
| What was recorded? | [SanctuaryReceipt.cs](SanctuaryReceipt.cs) |

Suppose two summaries repeat one receipt. How many independent observations
does that establish? Both share one source. Independent witnessing is still
unresolved. [Explore the Prime example](../../docs/GOVERNANCE_MODEL.md#reading-a-prime-receipt).

[Try status](../Sanctuary.Cli/README.md) · [Check the tests](../../tests/Sanctuary.Core.Tests/README.md)
