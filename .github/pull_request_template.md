# Public-Surface Summary

Briefly describe the Project Sanctuary documentation, boundary or admitted core change.
Identify the public evidence used to check it. Keep raw receipts private.

# Public Purpose

Explain how this improves public understanding, safety, release control,
disclosure posture, Project Bicycle lab testing, product test-release clarity,
or accountability.

# Boundary Check

- [ ] No private build, install, test, release, deployment, or reconstruction
      instructions were added.
- [ ] Code and test changes stay within the admitted scope in [AGENTS.md](../AGENTS.md).
- [ ] No datasets, fixtures, runtime payloads, generated audit material or
      private architecture contracts were added.
- [ ] No private corpus paths, local absolute paths, secrets, tokens, logs,
      model payloads, or operator-sensitive material were added.
- [ ] The change preserves the developer-preview boundary unless an explicit
      release gate admits new public material.

# Non-Claims

State what this pull request does not claim.

Examples:

- does not establish independent witnessing from a caller declaration;
- does not claim production readiness;
- does not grant identity, custody, governance authority, or legal authority;
- does not disclose private architecture, corpus lineage, local runtime
  payloads, or build capability.

# Withheld Material

If relevant, name the class of material intentionally withheld without exposing
the material itself.
