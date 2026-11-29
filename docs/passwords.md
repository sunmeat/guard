# Password validation

[Українська](uk/passwords.md) · [README](../README.md)

`Password` evaluates a configurable local policy. `StrongPassword` applies a higher minimum and a cap on sequential repetition by default. You can configure lengths, required character classes, repeated characters, and an offline denylist predicate with `PasswordPolicy`. The heuristic does not estimate entropy or query breach databases. Never concatenate credentials into custom messages.
