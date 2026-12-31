# What does a passing check establish?

In the [terminal demo](../src/Sanctuary.Cli/TERMINAL.md), local status can
succeed while every permission stays closed. This is evidence that the tool
reported its state under those conditions. A successful status check leaves
a different question open. Could an authorized participant complete a task
and show what changed?

## One reading, three tests

Consider the water-level example in [Futures](FUTURES.md). A gauge reads
zero. A second gauge is offline. A third repeats a reading from yesterday.
A worksheet that turns all three into zero gives an examiner no way to
tell a measurement from missing or outdated evidence.

| What changes | What to look for |
| --- | --- |
| A working gauge reports zero | The result retains the source and time of the measurement. |
| The gauge goes offline | The current value stays unknown. An earlier reading remains part of the history. |
| A later reading replaces the old one | Conclusions that depend on the reading get another look. Unrelated work can continue. |

Try the [local assessment](../src/Sanctuary.Cli/TERMINAL.md#industrial-public-alpha-1) with your own batch. The public preview does not include a
water monitoring service or the laboratory assessment tools.

## Check the test itself

A private evaluation found that one test interface rejected expressions
another interface could evaluate. Before attributing a failure to a model,
check whether the task reached it, whether it had the required information
and whether the action was permitted. If the test never supplied a legitimate
opportunity, report that gap separately.

Count related attempts together. Trying sixteen variations of one case
helps locate a problem. It still leaves open how the system will handle a
different case. Include examples that require opposite answers, explain
how you chose the expected outcome and state what you did not test.

When sharing results, identify the public revision and describe the check
using invented examples. Keep local records, account details and private
inputs out of issue reports. See [Support](../SUPPORT.md) for the distinction
between independent testing and official certification.
