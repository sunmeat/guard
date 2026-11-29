# Localization

[Українська](uk/localization.md) · [README](../README.md)

Built-in messages support English and Ukrainian. The default language follows `CultureInfo.CurrentUICulture`. Set `GuardOptions.Culture` to apply a culture per run. Unknown languages use English. Implement `IGuardMessageProvider` to translate codes across a plan, or use `WithMessage` for a literal per-rule override. Codes stay stable across languages.
