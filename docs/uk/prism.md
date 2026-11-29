# Експорт через Sunmeat.Prism

[English](../prism.md) · [README](../../README.uk.md)

Додайте `Sunmeat.Guard.Prism` і викликайте `result.ToPrism(PrismFormat.Json)` з його простору імен. Типовий формат — Prism Binary. Також доступні JSON, XML, YAML, TOML та CBOR. Експорт містить лічильники й повідомлення без початкової моделі. Десеріалізуйте до `GuardPrismReport`. Якщо власні повідомлення містять внутрішні дані, захищайте звіт так само, як дані застосунку.
